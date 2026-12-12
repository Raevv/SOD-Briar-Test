using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DewInternal;
using Mirror;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BriarMod
{
    // Creates Hero_Briar at runtime and registers it with the game. See docs/HERO_MOD_GUIDE.md §1-§3.
    //
    // The game has no API to add a hero. It finds heroes by reflection once, before mods load
    // (Dew.InitAllTypeReferences) and loads prefabs from Addressables through DewResources.database.
    // So we:
    //   1. clone the stock Hero_Vesper prefab (+ its default skin) under an inactive, hidden root;
    //   2. swap the Hero_Vesper component for Hero_Briar, give it its own Mirror assetId;
    //   3. write our entries into DewResources.database (BriarPatches serves the objects instead of Addressables);
    //   4. add Hero_Briar to Dew._allHeroes and create its profile entries;
    //   5. undo everything in Unregister() (mod unload / live reload).
    internal static class BriarRegistry
    {
        public const string HeroName = "Hero_Briar";
        public const string SkinName = "Skin_Briar_Default";          // = Skin.GetDefaultSkin("Hero_Briar")
        public const string SourceHeroName = "Hero_Vesper";
        public const string SourceSkinName = "Skin_Vesper_Default";

        // Our own GUIDs (never real Addressables keys) and Mirror assetId range 0x42524900+ ("BRI").
        public const string HeroGuid = "local.sodmodding.briar.hero.v1";
        public const string SkinGuid = "local.sodmodding.briar.skin.default.v1";
        public const uint HeroAssetId = 0x42524901;

        public static readonly Color MainColor = new Color(0.78f, 0.06f, 0.16f); // blood red

        // guid -> runtime object, read by BriarPatches (DewResources.LoadRaw / Preload).
        public static readonly Dictionary<string, Object> ObjectsByGuid = new Dictionary<string, Object>();

        public static Hero_Briar HeroPrefab { get; private set; }
        public static Skin DefaultSkin { get; private set; }
        public static bool IsRegistered { get; private set; }

        private static GameObject _root;

        // ---------------------------------------------------------------- registration

        public static IEnumerator RegisterWhenReady()
        {
            // Resource database first, then the build profile and the save profile.
            while (DewResources.database == null) yield return null;
            while (DewBuildProfile.current == null || DewBuildProfile.current.content == null) yield return null;
            while (DewSave.profileMain == null || DewSave.profileStats == null) yield return null;

            try
            {
                Register();
            }
            catch (Exception e)
            {
                BriarLog.Error("Registration FAILED, rolling back.", e);
                Unregister();
            }
        }

        private static void Register()
        {
            if (IsRegistered) return;
            DewResourceDatabase db = DewResources.database;

            if (db.netObjectAssetIdToGuid.TryGetValue(HeroAssetId, out string taken) && taken != HeroGuid)
                throw new InvalidOperationException($"Mirror assetId {HeroAssetId} already used by {taken}");

            _root = new GameObject("Briar_RuntimeResources");
            _root.hideFlags = HideFlags.HideAndDontSave;
            _root.SetActive(false); // children never Awake: they are prefabs, not live objects
            Object.DontDestroyOnLoad(_root);

            DefaultSkin = CreateSkin();
            HeroPrefab = CreateHero();

            RegisterResource(db, HeroGuid, HeroName, typeof(Hero_Briar), HeroPrefab.gameObject, HeroAssetId);
            RegisterResource(db, SkinGuid, SkinName, typeof(Skin), DefaultSkin.gameObject, 0);

            AddToAllHeroes();
            EnsureProfileEntries();

            IsRegistered = true;
            BriarLog.Info($"Hero_Briar registered (clone of {SourceHeroName}, assetId {HeroAssetId}, skin {SkinName}). Heroes known: {Dew.allHeroes.Count}");
        }

        private static Skin CreateSkin()
        {
            Skin source = DewResources.GetByName<Skin>(SourceSkinName);
            if (source == null) throw new InvalidOperationException("Stock skin not found: " + SourceSkinName);

            GameObject go = Object.Instantiate(source.gameObject, _root.transform, false);
            go.name = SkinName;
            Skin skin = go.GetComponent<Skin>();
            skin.name = SkinName;          // Skin.IsValidFor checks name.StartsWith("Skin_Briar")
            skin.category = HeroName;
            skin.rarity = SkinRarity.Default;
            skin.requiredLevel = 0;
            skin.generatedFromServer = false;
            skin.dlcIds = new string[0];
            return skin;
        }

        private static Hero_Briar CreateHero()
        {
            Hero source = DewResources.GetByShortTypeName<Hero>(SourceHeroName);
            if (source == null) throw new InvalidOperationException("Stock hero not found: " + SourceHeroName);

            GameObject go = Object.Instantiate(source.gameObject, _root.transform, false);
            go.name = HeroName;

            // Swap Hero_Vesper -> Hero_Briar, keeping every serialized value of the Hero hierarchy.
            Hero oldHero = go.GetComponent<Hero>();
            Dictionary<FieldInfo, object> values = CaptureSerializedFields(oldHero, typeof(Hero));
            Hero_Briar hero = go.AddComponent<Hero_Briar>();
            foreach (KeyValuePair<FieldInfo, object> kv in values)
            {
                try { kv.Key.SetValue(hero, kv.Value); }
                catch (Exception e) { BriarLog.Warn($"Field {kv.Key.DeclaringType.Name}.{kv.Key.Name} not copied: {e.Message}"); }
            }
            int replaced = ReplaceReferences(go, oldHero, hero);
            Object.DestroyImmediate(oldHero);
            hero.name = HeroName;

            // Placeholder identity. Skills, stats, model and icon stay Vesper's for step 1.
            hero.classType = Hero.HeroClassType.MeleeAttacker;
            hero.mainColor = MainColor;

            // Mirror: our own assetId so clients can resolve the spawned object (SpawnManager handler).
            NetworkIdentity identity = go.GetComponent<NetworkIdentity>();
            if (identity == null) throw new InvalidOperationException("Cloned hero has no NetworkIdentity");
            typeof(NetworkIdentity).GetField("_assetId", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(identity, HeroAssetId);
            identity.sceneId = 0;
            typeof(NetworkIdentity).GetMethod("InitializeNetworkBehaviours", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(identity, null);

            BriarLog.Info($"Cloned {SourceHeroName}: {values.Count} fields copied, {replaced} references rebound, assetId={identity.assetId}");
            return hero;
        }

        private static void RegisterResource(DewResourceDatabase db, string guid, string name, Type type, Object obj, uint assetId)
        {
            ObjectsByGuid[guid] = obj;
            db.nameToGuid[name] = guid;
            db.guidToName[guid] = name;
            db.guidToType[guid] = type;
            if (!db.allGuids.Contains(guid)) db.allGuids.Add(guid);
            if (type != typeof(Skin)) // Skin is looked up by name only; never overwrite the stock Skin type entry
            {
                db.typeToGuid[type] = guid;
                db.typeNameToGuid[type.Name] = guid;
                db.typeNameToType[type.Name] = type;
            }
            if (assetId != 0)
            {
                db.netObjectAssetIdToGuid[assetId] = guid;
                db.guidToNetAssetId[guid] = assetId;
            }
        }

        // Dew.allHeroes is built once (AfterAssembliesLoaded) before mods load: add our type to the private list.
        private static void AddToAllHeroes()
        {
            IReadOnlyList<Type> _ = Dew.allHeroes; // make sure the lists are built
            List<Type> list = AllHeroesField();
            list.RemoveAll(t => t.Name == HeroName); // drop a stale copy from a previous load of this mod
            list.Add(typeof(Hero_Briar));
        }

        private static List<Type> AllHeroesField()
        {
            FieldInfo f = typeof(Dew).GetField("_allHeroes", BindingFlags.Static | BindingFlags.NonPublic);
            return (List<Type>)f?.GetValue(null) ?? throw new InvalidOperationException("Dew._allHeroes not found");
        }

        // What DewProfile.Validate would create for a new hero (decompiled/Dew.Core/DewProfile.cs l.714),
        // plus unlocking the hero and its default skin. Done by hand: Validate ran before our mod loaded.
        private static void EnsureProfileEntries()
        {
            DewProfile p = DewSave.profileMain;

            if (!p.heroes.TryGetValue(HeroName, out DewProfile.UnlockData unlock) || unlock == null)
                p.heroes[HeroName] = unlock = new DewProfile.UnlockData();
            unlock.status = UnlockStatus.Complete;
            unlock.isNewHeroOrHeroSkill = false;
            unlock.didReadMemory = true;

            if (!p.heroUnlockedStarSlots.TryGetValue(HeroName, out DewProfile.HeroStarSlotUnlockData slots) || slots == null)
                p.heroUnlockedStarSlots[HeroName] = slots = new DewProfile.HeroStarSlotUnlockData();

            if (!p.heroLoadouts.TryGetValue(HeroName, out List<HeroLoadoutData> loadouts) || loadouts == null)
                p.heroLoadouts[HeroName] = loadouts = new List<HeroLoadoutData>();
            while (loadouts.Count < HeroLoadoutData.HeroLoadoutCount) loadouts.Add(new HeroLoadoutData());
            for (int i = 0; i < loadouts.Count; i++)
            {
                if (loadouts[i] == null) loadouts[i] = new HeroLoadoutData();
                loadouts[i].Validate_Imp(HeroName, isRepair: true, checkStarLevels: false, slots);
            }

            if (!p.heroEquippedAccs.ContainsKey(HeroName) || p.heroEquippedAccs[HeroName] == null)
                p.heroEquippedAccs[HeroName] = new List<string>();
            if (!p.heroSelectedSkins.TryGetValue(HeroName, out string skin) || string.IsNullOrEmpty(skin))
                p.heroSelectedSkins[HeroName] = SkinName;
            if (!p.receivedLevelUpRewards.ContainsKey(HeroName))
                p.receivedLevelUpRewards[HeroName] = 0;

            // Lobby settings (one set per save key, e.g. "default"): DewPlayer.CmdSetHeroType reads
            // heroSelectedLoadoutIndex[hero]. Sets created later call PreferredGameSettings.Validate,
            // which already includes Hero_Briar because it is in Dew.allHeroes.
            foreach (PreferredGameSettings settings in p.preferredGameSettings.Values)
            {
                if (settings == null) continue;
                if (settings.heroSelectedLoadoutIndex == null) settings.heroSelectedLoadoutIndex = new Dictionary<string, int>();
                if (!settings.heroSelectedLoadoutIndex.ContainsKey(HeroName)) settings.heroSelectedLoadoutIndex[HeroName] = 0;
            }

            p.UnlockSkin(SkinName, "local.sodmodding.briar");
            if (p.skins.TryGetValue(SkinName, out DewProfile.CosmeticsData cos)) cos.isNew = false;

            DewProfileStats stats = DewSave.profileStats;
            if (!stats.heroes.TryGetValue(HeroName, out DewProfileStats.HeroData hd) || hd == null)
                stats.heroes[HeroName] = new DewProfileStats.HeroData();
        }

        // ---------------------------------------------------------------- unregistration

        public static void Unregister()
        {
            try
            {
                DewResourceDatabase db = DewResources.database;
                if (db != null)
                {
                    foreach (string guid in new[] { HeroGuid, SkinGuid })
                    {
                        db.guidToName.Remove(guid);
                        db.guidToType.Remove(guid);
                        db.allGuids.Remove(guid);
                        db.guidToNetAssetId.Remove(guid);
                    }
                    if (db.nameToGuid.TryGetValue(HeroName, out string g1) && g1 == HeroGuid) db.nameToGuid.Remove(HeroName);
                    if (db.nameToGuid.TryGetValue(SkinName, out string g2) && g2 == SkinGuid) db.nameToGuid.Remove(SkinName);
                    if (db.typeNameToGuid.TryGetValue(HeroName, out string g3) && g3 == HeroGuid) db.typeNameToGuid.Remove(HeroName);
                    db.typeNameToType.Remove(HeroName);
                    foreach (Type t in db.typeToGuid.Where(kv => kv.Value == HeroGuid).Select(kv => kv.Key).ToList())
                        db.typeToGuid.Remove(t);
                    if (db.netObjectAssetIdToGuid.TryGetValue(HeroAssetId, out string g4) && g4 == HeroGuid)
                        db.netObjectAssetIdToGuid.Remove(HeroAssetId);
                }
                ClearByTypeCache();
                try { AllHeroesField().RemoveAll(t => t.Name == HeroName); } catch { }
            }
            catch (Exception e)
            {
                BriarLog.Error("Unregister: database cleanup failed", e);
            }

            ObjectsByGuid.Clear();
            if (_root != null) Object.Destroy(_root);
            _root = null;
            HeroPrefab = null;
            DefaultSkin = null;
            if (IsRegistered) BriarLog.Info("Hero_Briar unregistered.");
            IsRegistered = false;
            // Profile entries are left alone: the game's own DewProfile.Validate drops unknown heroes.
        }

        // DewResources caches GetByType results; drop entries pointing at our (soon destroyed) objects.
        private static void ClearByTypeCache()
        {
            FieldInfo f = typeof(DewResources).GetField("_byTypeCache", BindingFlags.Static | BindingFlags.NonPublic);
            if (!(f?.GetValue(null) is IDictionary cache)) return;
            List<object> stale = new List<object>();
            foreach (DictionaryEntry e in cache)
            {
                if (e.Value is Object o && (o == null || ObjectsByGuid.ContainsValue(o) || o.name == HeroName)) stale.Add(e.Key);
            }
            foreach (object k in stale) cache.Remove(k);
        }

        // ---------------------------------------------------------------- helpers

        // Unity-serialized fields (public or [SerializeField], not static/readonly/[NonSerialized]) from startType up.
        private static Dictionary<FieldInfo, object> CaptureSerializedFields(Component source, Type startType)
        {
            Dictionary<FieldInfo, object> result = new Dictionary<FieldInfo, object>();
            for (Type t = startType; t != null && typeof(Component).IsAssignableFrom(t); t = t.BaseType)
            {
                foreach (FieldInfo f in t.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (f.IsStatic || f.IsInitOnly || f.IsNotSerialized) continue;
                    if (!f.IsPublic && f.GetCustomAttribute<SerializeField>() == null && f.GetCustomAttribute<SerializeReference>() == null) continue;
                    try { result[f] = f.GetValue(source); } catch { }
                }
            }
            return result;
        }

        // Other components of the clone that pointed at the old Hero component now point at the new one.
        private static int ReplaceReferences(GameObject root, Component oldC, Component newC)
        {
            int count = 0;
            foreach (Component c in root.GetComponentsInChildren<Component>(true))
            {
                if (c == null || c == oldC || c == newC) continue;
                for (Type t = c.GetType(); t != null && typeof(Component).IsAssignableFrom(t); t = t.BaseType)
                {
                    foreach (FieldInfo f in t.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        if (f.IsStatic || f.IsInitOnly) continue;
                        object v;
                        try { v = f.GetValue(c); } catch { continue; }
                        if (v is Object uo && uo == oldC && f.FieldType.IsAssignableFrom(newC.GetType()))
                        {
                            f.SetValue(c, newC);
                            count++;
                        }
                        else if (v is Array arr && arr.GetType().GetElementType().IsAssignableFrom(newC.GetType()))
                        {
                            for (int i = 0; i < arr.Length; i++)
                            {
                                if (arr.GetValue(i) is Object e && e == oldC) { arr.SetValue(newC, i); count++; }
                            }
                        }
                    }
                }
            }
            return count;
        }
    }
}
