using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace BriarMod
{
    // Briar's own model, built in Unity 6000.0.77f1 (unity/BriarAssets, tools/build-assets.ps1)
    // and loaded from mods/Briar/assets/briar.bundle.
    //
    // Two paths, chosen by what the bundle contains:
    //  * "Briar_Model" (Briar's real model, from the local briar.glb, generic rig + her own clips) — preferred.
    //    Vesper's Animator is removed and ours takes the game's controller ("Base Controller"); Briar's clips
    //    are set in the skin's EntityModel (idle/run/stagger/death/lobby), which the game applies itself
    //    (EntityAnimation.SetupModel). Ability animations are swapped by BriarAnimations (ResolveAbilityClip patch).
    //  * "Briar_TestModel" (step 4 mannequin, humanoid): copies the pose of Vesper's invisible skeleton
    //    (HumanPoseHandler retargeting).
    // In both cases our materials are converted to the game's character shader (Dew/Dew Entity).
    internal static class BriarModel
    {
        public const string BundleFile = "assets/briar.bundle";
        public const string MannequinAsset = "Briar_TestModel";
        public const string BriarAsset = "Briar_Model";
        public static readonly string[] ModelNames = { BriarAsset, MannequinAsset };

        private static AssetBundle _bundle;
        public static Avatar ModelAvatar { get; private set; }
        public static readonly Dictionary<string, AnimationClip> Clips = new Dictionary<string, AnimationClip>();

        public static bool Load(string modPath)
        {
            if (_bundle != null) return true;
            string path = Path.Combine(modPath, BundleFile);
            if (!File.Exists(path)) { BriarLog.Warn("No model bundle at " + path + ": keeping Vesper's body."); return false; }
            // On a mod reload, the previous copy of this assembly may still hold the bundle (its OnDestroy
            // runs at the end of the frame): Unity refuses to load the same bundle twice, so free it first.
            foreach (AssetBundle loaded in AssetBundle.GetAllLoadedAssetBundles().ToList())
            {
                if (loaded != null && loaded.GetAllAssetNames().Any(n => n.EndsWith("briar_testmodel.prefab")))
                {
                    BriarLog.Info("Unloading a previous copy of the bundle (mod reload)");
                    loaded.Unload(true);
                }
            }
            _bundle = AssetBundle.LoadFromFile(path);
            if (_bundle == null) { BriarLog.Error("AssetBundle.LoadFromFile failed: " + path); return false; }
            Clips.Clear();
            foreach (AnimationClip c in _bundle.LoadAllAssets<AnimationClip>()) Clips[c.name] = c;
            BriarLog.Info($"Bundle loaded: {_bundle.GetAllAssetNames().Length} assets, {Clips.Count} clips ({string.Join(", ", Clips.Keys)})");
            return true;
        }

        // Spell icons: LoL's hud/icons2d/*.dds, put in the bundle as textures by BriarBuild (BuildIcons).
        private static readonly Dictionary<string, Sprite> Icons = new Dictionary<string, Sprite>();

        public static Sprite GetIcon(string name)
        {
            if (Icons.TryGetValue(name, out Sprite s) && s != null) return s;
            if (_bundle == null) return null;
            Texture2D tex = _bundle.LoadAsset<Texture2D>(name);
            if (tex == null) { BriarLog.Warn($"Icon {name} not in the bundle (rebuild with tools/build-assets.ps1)"); return null; }
            s = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            s.name = "Briar_Icon_" + name;
            Icons[name] = s;
            return s;
        }

        public static void Unload()
        {
            Meshes.Clear();
            foreach (Sprite s in Icons.Values) if (s != null) Object.Destroy(s);
            Icons.Clear();
            if (_bundle != null) _bundle.Unload(true); // also destroys objects loaded from it
            _bundle = null;
            ModelAvatar = null;
            Clips.Clear();
            BriarAnimations.Clear();
        }

        public static AnimationClip Clip(string name) => name != null && Clips.TryGetValue(name, out AnimationClip c) ? c : null;

        // W Blood Frenzy look: two copies of the mesh made by BriarBuild (same submeshes/materials; normal hides
        // HeadFrenzy + FrenzyDaggers, frenzy hides HeadBase + ShackleBlades). Null with an older bundle.
        private static readonly Dictionary<string, Mesh> Meshes = new Dictionary<string, Mesh>();

        public static Mesh GetMesh(string name)
        {
            if (Meshes.TryGetValue(name, out Mesh m) && m != null) return m;
            m = _bundle != null ? _bundle.LoadAsset<Mesh>(name) : null;
            if (m != null) Meshes[name] = m;
            return m;
        }

        // Replaces the visible body of a (cloned, inactive) skin by our model.
        public static void ApplyToSkin(Skin skin)
        {
            if (_bundle == null) return;
            GameObject prefab = _bundle.LoadAsset<GameObject>(BriarAsset);
            bool native = prefab != null;
            if (!native) prefab = _bundle.LoadAsset<GameObject>(MannequinAsset);
            if (prefab == null) { BriarLog.Error("Bundle has no model prefab"); return; }

            EntityModel model = skin.GetComponent<EntityModel>();
            Animator vesperAnimator = skin.GetComponentsInChildren<Animator>(true).FirstOrDefault();
            RuntimeAnimatorController gameController = vesperAnimator != null ? vesperAnimator.runtimeAnimatorController : null;
            Material gameMat = skin.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(r => r.sharedMaterial).FirstOrDefault(m => m != null);

            // 1. Our model, as a child of the skin root.
            GameObject ours = Object.Instantiate(prefab, skin.transform, false);
            ours.name = prefab.name;
            Animator ourAnimator = ours.GetComponent<Animator>();
            Renderer[] ourRenderers = ours.GetComponentsInChildren<Renderer>(true);
            int converted = ConvertMaterials(ourRenderers, gameMat);

            // 2. Remove Vesper's body and weapon meshes (keep particles/trails: they are VFX).
            int removed = 0;
            foreach (Renderer r in skin.GetComponentsInChildren<Renderer>(true))
            {
                if (ourRenderers.Contains(r)) continue;
                if (r is SkinnedMeshRenderer || r is MeshRenderer) { Object.DestroyImmediate(r); removed++; }
            }
            if (model != null) model.bodyRenderers = ourRenderers; // hit flash, dissolve on death...

            string anim;
            if (native)
            {
                // The game picks model.GetComponentInChildren<Animator>() (depth-first, in child order):
                // it must find ours, not Vesper's. First child + Vesper's removed.
                ours.transform.SetSiblingIndex(0);
                if (vesperAnimator != null) Object.DestroyImmediate(vesperAnimator);
                if (ourAnimator != null)
                {
                    ourAnimator.runtimeAnimatorController = gameController;
                    ourAnimator.applyRootMotion = false;
                }
                anim = ConfigureNativeClips(model);
            }
            else
            {
                ModelAvatar = ourAnimator != null ? ourAnimator.avatar : null;
                if (ourAnimator != null) Object.DestroyImmediate(ourAnimator);
                bool canRetarget = vesperAnimator != null && vesperAnimator.isHuman && ModelAvatar != null && ModelAvatar.isHuman;
                if (canRetarget) ours.AddComponent<BriarPoseMirror>();
                anim = canRetarget ? "humanoid retarget" : "NONE";
            }
            BriarLog.Info($"Model '{ours.name}' applied to {skin.name}: {ourRenderers.Length} renderers, {converted} materials -> " +
                          $"{(gameMat ? gameMat.shader.name : "NO game material")}, {removed} Vesper renderers removed, " +
                          $"controller={(gameController ? gameController.name : "none")}, animation: {anim}");
        }

        // Briar's clips in the slots the game reads from EntityModel (applied by EntityAnimation.SetupModel).
        private static string ConfigureNativeClips(EntityModel model)
        {
            if (model == null) return "no EntityModel";
            AnimationClip idle = Clip("Idle1_Base"), run = Clip("Run_Base");
            if (idle != null) model.idle = new AnimationClipWithSpeed { clip = idle, speed = 1f };
            if (run != null)
            {
                // 8-direction strafing: Briar only has a forward run, used for every direction for now.
                model.runForwardClip = model.runForwardRightClip = model.runRightClip = model.runBackwardRightClip =
                    model.runBackwardClip = model.runBackwardLeftClip = model.runLeftClip = model.runForwardLeftClip = run;
            }
            AnimationClip stagger = Clip("KnockUp"), death = Clip("Death"), lobby = idle; // lobby needs a looping clip
            if (stagger != null) model.stagger = new AnimationClipWithSpeed { clip = stagger, speed = 1f };
            if (death != null) model.death = new AnimationClipWithSpeed { clip = death, speed = 1f };
            if (lobby != null) model.lobby = new AnimationClipWithSpeed { clip = lobby, speed = 1f };
            model.abilityAnimationReplacements?.Clear(); // Vesper's own replacements don't apply to Briar's rig
            return $"native (idle={idle?.name}, run={run?.name}, stagger={stagger?.name}, death={death?.name}, lobby={lobby?.name})";
        }

        // Our materials -> copies of the game's character material, keeping our color and base texture.
        // Property names are shared with URP/Lit (_BaseColor, _BaseMap, _Smoothness...), checked with briar_model.
        private static int ConvertMaterials(Renderer[] renderers, Material gameMat)
        {
            if (gameMat == null) return 0;
            Dictionary<Material, Material> done = new Dictionary<Material, Material>();
            foreach (Renderer r in renderers)
            {
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    Material src = mats[i];
                    if (src == null) continue;
                    if (!done.TryGetValue(src, out Material dst))
                    {
                        dst = new Material(gameMat) { name = src.name + " (Dew)" };
                        // Drop Vesper's maps; keep only our look.
                        foreach (string kw in new[] { "_METALLICSPECGLOSSMAP", "_NORMALMAP", "_OCCLUSIONMAP", "_EMISSION" }) dst.DisableKeyword(kw);
                        foreach (string tex in new[] { "_MetallicGlossMap", "_BumpMap", "_OcclusionMap", "_EmissionMap", "_SpecGlossMap" })
                            if (dst.HasProperty(tex)) dst.SetTexture(tex, null);
                        Texture baseTex = src.HasProperty("_BaseMap") ? src.GetTexture("_BaseMap") : src.mainTexture;
                        Color color = src.HasProperty("_BaseColor") ? src.GetColor("_BaseColor") : src.color;
                        dst.SetTexture("_BaseMap", baseTex);
                        dst.SetTexture("_MainTex", baseTex);
                        dst.SetColor("_BaseColor", color);
                        dst.SetColor("_Color", color);
                        dst.SetFloat("_Metallic", 0f);
                        dst.SetFloat("_Smoothness", src.HasProperty("_Smoothness") ? src.GetFloat("_Smoothness") : 0.2f);
                        dst.SetFloat("_OcclusionStrength", 1f);
                        dst.SetColor("_EmissionColor", Color.black);
                        done[src] = dst;
                    }
                    mats[i] = dst;
                }
                r.sharedMaterials = mats;
            }
            return done.Count;
        }
    }

    // On the mannequin instance: follows the pose of the game's Animator (Vesper's skeleton) via humanoid retargeting.
    // No serialized fields on purpose: everything is resolved at runtime (this class lives in a mod assembly).
    public class BriarPoseMirror : MonoBehaviour
    {
        private Animator _source;
        private HumanPoseHandler _from, _to;
        private HumanPose _pose;

        private void Start()
        {
            EntityModel model = GetComponentInParent<EntityModel>(true);
            Transform searchRoot = model != null ? model.transform : transform.parent;
            _source = searchRoot != null ? searchRoot.GetComponentsInChildren<Animator>(true).FirstOrDefault(a => a.isHuman && !a.transform.IsChildOf(transform)) : null;
            Avatar avatar = BriarModel.ModelAvatar;
            if (_source == null || avatar == null)
            {
                BriarLog.Warn($"PoseMirror on {name}: source={(_source != null)}, avatar={(avatar != null)} -> disabled");
                enabled = false;
                return;
            }
            _from = new HumanPoseHandler(_source.avatar, _source.transform);
            _to = new HumanPoseHandler(avatar, transform);
        }

        private void LateUpdate()
        {
            if (_source == null || _from == null) return;
            _from.GetHumanPose(ref _pose);
            _to.SetHumanPose(ref _pose);
            transform.SetPositionAndRotation(_source.transform.position, _source.transform.rotation);
        }

        private void OnDestroy()
        {
            _from?.Dispose();
            _to?.Dispose();
        }
    }
}
