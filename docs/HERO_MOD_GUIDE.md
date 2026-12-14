# Guide technique : ajouter un Traveler jouable à Shape of Dreams

> Projet : mod Briar (fan project non officiel). Rédigé le 2026-12-12 pour le jeu **r.1.4.2.1_s** (build Steam 26040602), Unity **6000.0.77f1**.
>
> **Légende**
> - ✅ **Vérifié** : lu dans le code décompilé (`decompiled/…`) ou dans les fichiers du jeu/des mods, avec le chemin.
> - ⚠️ **Supposé** : déduit, pas encore testé en jeu. À confirmer pendant l'implémentation.
>
> Les chemins `decompiled/...` et `references/...` sont locaux (non versionnés). Pour les régénérer, voir `CLAUDE.md`.
> Le code décompilé change à chaque mise à jour du jeu : re-décompile après un patch et revérifie les points ✅ critiques.

---

## 0. Le système de mods : ce que dit le code (et où il contredit la doc)

Fichiers clés : `decompiled/Dew.Core/DewMod.cs`, `ModBehaviour.cs`, `ModMetadata.cs`, `ModItem.cs`, `LoadedModInstance.cs`.

| Sujet | Réalité dans le code | Écart avec doc/prompt |
|---|---|---|
| Dossiers scannés ✅ | `GetAllLocalModDirectories()` : `../Mods` et `Mods` (relatifs au dossier du jeu), ou `-modDir` en option de lancement ; puis les items Workshop abonnés (`AddSteamSubscribedMods`). | – |
| metadata.json ✅ | Lu par `JsonUtility` dans `ModMetadata` qui n'a que `id`, `name`, `author`, `modVer`, `assemblies`. `id`, `name`, `author` sont obligatoires (`AssertRequiredFieldMetadata`). | **`supportedGameVer`, `dependencies`, `loadBefore/After` sont ignorés** (le template officiel met `supportedGameVer`, sans effet). |
| `assemblies` ✅ | Motifs avec jokers (`EqualsWildcard`) appliqués aux chemins relatifs du dossier du mod, ex. `"bin/*.dll"`. | – |
| Chargement des DLL ✅ | `File.ReadAllBytes` → Mono.Cecil renomme l'assembly en `Nom_<ticks>` → `Assembly.Load(bytes)`. | **Chaque rechargement crée un NOUVEL assembly** ; l'ancien reste en mémoire (impossible de décharger en Mono). Les types statiques de l'ancienne copie existent toujours → les mods de richie ont tout un système « stale copy guard ». `Assembly.Location` est vide : utiliser `mod.path` pour trouver ses fichiers. |
| Point d'entrée ✅ | Tous les `ModBehaviour` non abstraits sont ajoutés à un GameObject conteneur **inactif**, `instance` est assigné, puis le conteneur est activé → `Awake()` voit déjà `mod`/`instance`. | – |
| Commandes console ✅ | Méthodes marquées `[ConsoleCommand("desc", "nom")]` (classe imbriquée `ModBehaviour.ConsoleCommandAttribute`) enregistrées automatiquement ; retirées au déchargement. | – |
| `isAlteringGameplay` ✅ | Champ de `LoadedModInstance` → `instance.isAlteringGameplay = true` dans le code. Mis à `true` automatiquement si le mod a un dossier `overrides/`. | Ce n'est **pas** un champ de metadata.json. |
| Harmony ✅ | `harmony` = `new Harmony(mod.metadata.id + Guid)`. Harmony **2.3.6**. | ⚠️ **Bug du template** : `harmony.UnpatchAll()` sans argument retire les patchs de **tous** les mods (vérifié dans `0Harmony.dll` : `IDCheck` = `harmonyID == null || ...`). Toujours utiliser `harmony.UnpatchAll(harmony.Id)`. |
| Contenu « étranger » ✅ | `RefreshForeignContentHash()` : hash des noms de types `Actor` venant des DLL de mods. S'il n'est pas vide, la partie est marquée « modded » (`isGameplayAltered`). | **Aucune vérification automatique** que l'hôte et les clients ont les mêmes mods/versions : à faire soi-même (voir §3.6). |
| Cross-play ✅ | `IsHostingCrossPlayLobby()` bloque le chargement des mods dans un lobby cross-play. | Conforme. |
| Config ✅ | Champs publics de type `ModConfig` → JSON dans `<persistentDataPath>/QuickSave/Mods/<modId>/`. | – |
| JSON Overrides ✅ | Dossier `overrides/` dans le mod ; paramètres disponibles dans `<Jeu>/RawData/!ModResources/overrides/*.json` (dont `Heroes`, `Skills`, `Ai_*`, `Se_*`…). | Conforme à la doc. Utile pour équilibrer, **inutile pour créer un héros**. |
| Ce que fait le chargeur ✅ | Charge les DLL, ajoute les ModBehaviour, enregistre les overrides. **Rien d'autre** : pas d'API pour enregistrer un héros, un prefab ou un asset bundle. | Tout l'enregistrement de contenu se fait par réflexion et Harmony (voir §3). |

Sur la doc communautaire `sod-docs.shshx-one.xyz` (BepInEx) : le chargeur officiel n'utilise pas BepInEx, ignorer cette partie. Le manuel `docs/community/modding/` (chapitres 01 à 11) est fiable et cohérent avec le code ; le chapitre 11 (« adding new things ») est à lire avant d'implémenter.

---

## 1. Comment le jeu définit un Traveler (exemple : Lacerta)

### 1.1 La classe C# ne contient presque rien ✅
`decompiled/Dew.Contents/Hero_Lacerta.cs` hérite de `Hero` et ne gère que la queue animée (`TailAnimator2`, récupéré via `Visual.model.GetCustomMapping<…>("tailAnimator")`). **Toutes les données (stats, compétences, modèle, icône, couleur) sont dans le prefab Unity**, pas dans le code.

Hiérarchie ✅ : `Hero` (`Dew.Core/Hero.cs`) → `Entity` (`Entity.cs`) → `Actor` (`Actor.cs`) → `DewNetworkBehaviour` → `Mirror.NetworkBehaviour`.
`Hero` exige `[RequireComponent(typeof(HeroSkill))]`.

Champs du prefab `Hero` ✅ (`Hero.cs`) : `icon` (Sprite), `mainColor`, `classType` (`HeroClassType` : RangedAttacker, MeleeAttacker, RangedMage…), `difficulty`, `decoConstellationPrefab`, `cDisplayBaseAngle`, `cDestruction/cLife/cImagination/cFlexible` (`HeroConstellationSettings` : emplacements d'étoiles), `excludeFromPool`.
Champs réseau (SyncVar) : `loadout` (`HeroLoadoutData`), `skin`, `accessories`, `_exp`, `_isKnockedOut`, `isInCombat`.

Autres composants du prefab (vus dans le clonage de Yone, `references/Yone/src/YoneTravelerRegistry.cs` l.1422-1535) ✅ : `HeroSkill`, `EntityAbility` (attaque de base : `attackAbilityPreset` = `AssetRef<AttackTrigger>`), `NetworkIdentity`, `EntityVisual`/`EntityAnimation`, stats d'entité (copiées via `RepairHeroBaseStatContract`).

### 1.2 Enregistrement dans la liste des personnages ✅
- `Dew.allHeroes` (`Dew.Core/Dew.cs` l.332) est rempli par `Dew.InitAllTypeReferences()` (l.3660, `[RuntimeInitializeOnLoadMethod(AfterAssembliesLoaded)]`) : **réflexion** sur tous les assemblies chargés, tout type non abstrait sous-classe de `Hero` est ajouté. Même mécanisme pour `SkillTrigger` (`allSkills`), `Gem`, `StarEffect`, `Monster`, etc.
- ⚠️ Conséquence (vérifiée par le comportement des mods de richie) : la liste est construite **avant** le chargement des mods. Un mod doit donc injecter son type dans le champ privé `Dew._allHeroes` par réflexion. Alternative : `Dew.ClearTypeReferences()` force une reconstruction complète, mais elle relirait aussi les copies périmées des rechargements précédents.
- `Dew.IsHeroIncludedInGame(name)` (l.3012) filtre selon `DewBuildProfile.current.content.availableHeroes`. Yone patche `DewGameContentSettings.Init` pour ne pas être filtré.
- Ordre d'affichage : `Dew.HeroOrder` (un héros absent de la liste passe à la fin).

### 1.3 Ressources : Addressables + `DewResources` ✅
`Dew.Core/DewResources.cs` + `Dew.Core/DewInternal/DewResourceDatabase.cs`.
- Tout est chargé via **Addressables**, par GUID : `DewResources.Load(guid)` → `Addressables.LoadAssetAsync`.
- `DewResourceDatabase` (ScriptableObject) contient les tables : `typeToGuid`, `typeNameToType`, `nameToGuid`, `guidToName`, `guidToType`, `typeAssemblyQualifiedNameToGuid`, `netObjectAssetIdToGuid`, `allGuids`, `heavyToLightGuidMap`…
- `DewResources.GetByType<Hero>(type)`, `GetByShortTypeName("Hero_Lacerta")`, `GetByName`, `GetNetworkedPrefab(assetId)` passent tous par ces tables.
- **Un héros moddé n'existe pas dans les Addressables.** Les mods de champions le résolvent ainsi (§3.2) : 1) écrire leurs entrées dans les tables de `DewResources.database` avec un GUID inventé (`"com.openai.sod.yone.hero.v1"`) ; 2) patcher `DewResources.Load/Preload/GetByType/GetByName/GetByShortTypeName/GetByGuid/GetNetworkedPrefab` pour renvoyer leurs objets créés à l'exécution quand le GUID est le leur.

### 1.4 Sélection dans le lobby ✅
- `Dew.UI/UI_Lobby_HeroList.cs` `Start()` : parcourt `Dew.allHeroes`, trie par `Dew.HeroOrder`, filtre `IsHeroIncludedInGame`, charge le prefab via `DewResources.GetByShortTypeName<Hero>(name)` et crée un `UI_Lobby_HeroList_Item`.
- `Dew.Core/PlayLobbyManager.cs` `Start()` : précharge `preload.AddType(hero.Name)` pour chaque héros.
- Choix : `DewPlayer.CmdSetHeroType(string)` (`Dew.Core/DewPlayer.cs` l.2651) lit dans le **profil local** `DewSave.profileMain.heroLoadouts[type]`, `heroEquippedAccs[type]`, `heroSelectedSkins[type]` puis envoie la `[Command] CmdSetHeroType_Imp` au serveur → SyncVar `selectedHeroType`.
- ⚠️ Il faut donc que le profil contienne des entrées pour le nouveau héros : le jeu les crée dans `DewProfile.Validate()` (`Dew.Core/DewProfile.cs` l.714 parcourt `Dew.allHeroes`). Les 3 mods patchent `DewProfile.Validate` et `DewProfileStats.Validate`. Il faut aussi un **Skin par défaut** (`Skin.cs`, `category = "Hero_X"`).
- Le jeu nettoie le profil des héros inconnus (l.780 : supprime les clés absentes de `allHeroes`) : si le mod est désactivé, les données du héros dans la sauvegarde peuvent être purgées (⚠️ à tester).

- ✅ **Piège vérifié, correctif confirmé en jeu (récompense au lancement)** : si on quitte le jeu pendant une partie, la partie est récompensée au lancement suivant, sur l'écran titre (`DewSave.profileMain.lastUnrewardedGameResult` -> `UI_PlayRewardAnnouncer.CheckReward`). Les mods se chargent alors que l'écran titre est déjà affiché : pour une partie avec un héros moddé, l'écran de maîtrise plante (`UI_HeroIcon.Setup`, héros encore inconnu) et reste bloqué avec son contenu par défaut (nom coréen, niveau 14, icône de Mist). Correctif : `mods/Briar/BriarRewardFix.cs` rejoue la maîtrise une fois Briar enregistrée.
### 1.5 Compétences ✅
`Dew.Core/HeroSkill.cs` :
- Emplacements `HeroSkillLocation` : `Q, W, E, R, Identity, Movement`.
- Le **héros** définit `loadoutQ`, `loadoutR`, `loadoutTrait` (= Identity) et `loadoutMovement` (= dash), des tableaux `AssetRef<SkillTrigger>[]` (plusieurs choix possibles dans le lobby). **W et E** sont les emplacements de compétences ramassées pendant la partie (pool commun).
- Attaque de base : pas dans `HeroSkill`, mais dans `EntityAbility.attackAbilityPreset` (`AttackTrigger`, ex. `Dew.Contents/At_Atk_LacertaRifle.cs`).

Chaîne de Lacerta (noms de fichiers dans `decompiled/Dew.Contents/`) :
| Rôle | Trigger (`St_` / `At_`) | Instance (`Ai_`) | Effets (`Se_`) |
|---|---|---|---|
| Attaque de base | `At_Atk_LacertaRifle` | `Ai_Atk_LacertaRifle`, `Ai_Atk_LacertaRifle_Crit` | – |
| Q | `St_Q_IncendiaryRounds` (classe vide) | `Ai_Q_IncendiaryRounds_Attack` | `Se_Q_IncendiaryRounds_EmpowerAttacks` |
| R | `St_R_QuickTrigger` (classe vide) | `Ai_R_QuickTrigger` → `Ai_R_QuickTrigger_Projectile` | – |
| Dash | `St_M_*` (communs : `St_M_FlashStep`, `St_M_NimbleDodge`…) | | |
| Étoiles (constellations) | `Star_Lacerta_*` / `Se_Star_Lacerta_*` | | |

Préfixes ✅ : `St_` = SkillTrigger, `At_` = AttackTrigger, `Ai_` = AbilityInstance, `Se_` = StatusEffect, `Gem_` = Essence, `Star_` = étoile de constellation, `Mon_` = monstre.

### 1.6 Stats ✅
- Valeurs par défaut lisibles dans `<Jeu>/RawData/en-US/travelers.json` (`baseStats`, `scalingStats` par héros). Ce fichier est un **export** pour les wikis, ce n'est pas la source du jeu (les vraies valeurs sont dans le prefab).
- Modifiables sans code via JSON Overrides (`RawData/!ModResources/overrides/Heroes*.json`).
- Les mods de champions clonent les stats d'un héros existant de même classe (`FindStatSourceByClass`, `RepairHeroBaseStatContract`).

### 1.7 Animations, VFX, sons ✅
- `EntityModel` (`Dew.Core/EntityModel.cs`) : `bodyRenderers`, `healthBarPosition`, `idle`, `runForwardClip`… (clips de locomotion), `fxLoop`, `fxDeath`, `deathBehavior`.
- `EntityAnimation` (`Dew.Core/EntityAnimation.cs`) : un `Animator` dont le `runtimeAnimatorController` est enveloppé dans un `AnimatorOverrideController` (l.537) ; gère `animator.isHuman` (masques haut du corps pour les humanoïdes).
- Animations de compétences : `DewAnimationClip` (ScriptableObject avec `entries`, `onlyUpperBody`, `overrideWalk`), référencées par `TriggerConfig.startAnim/endAnim` et jouées par `EntityAnimation.PlayAbilityAnimation`.
- Sons : `DewAudioClip` (ScriptableObject), `TriggerConfig.castVoice`.
- VFX : GameObjects enfants du prefab ; `FxPlay` (local), `FxPlayNetworked` / `FxPlayNewNetworked` (`Dew.Core/DewNetworkBehaviour.cs` l.224-272) → `DewEffect.PlayNetworked(netIdentity, effect)`. ⚠️ Cela suppose que l'effet fasse partie d'un prefab connu des deux côtés.

### 1.8 Icônes et localisation ✅
- Icône du héros : `Hero.icon` ; icône de compétence : `TriggerConfig.triggerIcon`.
- Textes : `DewLocalization` (`Dew.Core/DewLocalization.cs`), données `PerLanguageLocalizationData` (`DewInternal/`) : dictionnaires `ui`, `skills`, `stars`, `gems`…
- Nom du héros : clé UI **`"<TypeHero>_Name"`** (ex. `Hero_Briar_Name`, utilisée dans `Dew.UI/UI_Lobby_Constellations_*.cs`). Compétences : `DewLocalization.GetSkillKey(type)` → entrée de `skills`.
- Les mods patchent `DewLocalization.GetUIValue`, `TryGetUIValue` et le getter `data` (`references/Yone/src/YoneTravelerLocalizationPatch.cs`).

---

## 2. Comment une compétence est codée

### 2.1 Déclenchement ✅
`Dew.Core/AbilityTrigger.cs` (base de `SkillTrigger` et `AttackTrigger`) :
- `configs` : tableau de `TriggerConfig` (`Dew.Core/TriggerConfig.cs`), un par variante de cast.
- Champs de `TriggerConfig` : `_cooldownTime` (défaut 4 s), `_maxCharges`, `_addedCharges`, `startCharges`, `_manaCost`, `_minimumDelay`, `spawnedInstanceRef` (`AssetRef<AbilityInstance>`, **ce qui est créé au cast**), `appliedStatusEffectRef`, `startAnim`/`endAnim`, `castVoice`, `effectOnCast`, `channel`, `postDelay`, `castMethod` (`CastMethodData`), `targetValidator`, `faceForward`, `canReceiveCooldownReduction`, `unstoppableWhileCasting`, `triggerIcon`…
- `OnCastComplete(configIndex, info)` (l.1014) : dépense mana → cooldown (`OnCastCompleteSetCooldownTime`) → charges → délai minimum → limite la portée si `Point` → joue `endAnim` → crée `spawnedInstanceRef` via `CreateAbilityInstance(...)`.
- Les sous-classes du jeu (`St_Q_IncendiaryRounds`) sont **vides** : tout est configuré dans l'inspecteur Unity. Un mod sans prefab doit donc remplir `configs` par code (ce que fait Yone avec `ConfigureCast(TriggerConfig)`, `references/Yone/src/St_Yone_SpiritCleave.cs`) ou surcharger `OnCastComplete`.

### 2.2 Ciblage ✅
`CastMethodType` : `None, Cone, Arrow, Target, Point` (`Dew.Core/CastMethodType.cs`). `castMethod._angle`, `_radius`, `_range`, `pointData.range`. Validation de cible : `targetValidator` (`AbilityTargetValidator`). `CastInfo` contient `caster`, `angle`, `rotation`, `point`, `target`.

### 2.3 Hitbox et projectiles ✅
- Logique dans un `AbilityInstance` (`Dew.Core/AbilityInstance.cs`) : surcharger `OnCreate()` ou la coroutine `OnCreateSequenced()` (l.540).
- Exemple R de Lacerta (`Dew.Contents/Ai_R_QuickTrigger.cs`) : `if (!isServer) yield break;` → `Control.StartChannel(...)` → boucle de `CreateAbilityInstance<Ai_R_QuickTrigger_Projectile>(pos, rot, new CastInfo(caster, angle))` toutes les `fireInterval / attackSpeedMultiplier` s.
- Projectile (`Dew.Contents/Ai_R_QuickTrigger_Projectile.cs`) : hérite de `StandardProjectile` ; `OnEntity(EntityHit hit)` → `Damage(dmg).SetDirection(...).Dispatch(hit.entity)` ; `maxHitCount`.
- Zones : les mods font `Physics.OverlapSphere` + filtre secteur (`references/Yone/src/YoneCombat.cs` l.309, `BodyTouchesSector`).

### 2.4 Dégâts et scaling ✅
- `ScalingValue` (`Dew.Core/ScalingValue.cs`) : `baseValue`, `adFactor`, `apFactor`, `lvlFactor`, `armorFactor`, `addedHpFactor`, `critPercentageFactor`, `leveling` ; `GetValue(level, entity)`. Multiplicateur par niveau de compétence : `SkillDefaultPerLevelMultiplier = 1.25`.
- `AbilityInstance.Damage(ScalingValue, procCoefficient)` (l.636) → `DamageData` → `.SetDirection()`, `.DoAttackEffect(...)`, `.SetActor(...)`, `.Dispatch(target)`.
- Helpers d'entité : `owner.PhysicalDamage(amount, proc)`, `MagicDamage`, `PureDamage` (utilisés dans `YoneCombat.cs` l.395-576), `GiveShield(target, amount, duration)`.
- Effets de statut : `CreateStatusEffect<T>(victim, info)` (`Actor.cs` l.1223).

### 2.5 Cooldowns ✅
Dans `TriggerConfig` (`_cooldownTime`, charges), appliqués dans `OnCastCompleteSetCooldownTime`. Surchargeables : `GetCooldownTimeMultiplier(configIndex)` (Yone : `St_Yone_SpiritCleave.cs`). Réduction : `canReceiveCooldownReduction`, `abilityHaste` dans les stats.

### 2.6 Réseau (Mirror) ✅
- **Tout le gameplay tourne sur le serveur (hôte)** : `CreateAbilityInstance`, `CreateStatusEffect`, `Dispatch` sont `[Server]` (avertissement si `!NetworkServer.active`, `Actor.cs` l.1180). Pattern standard : `if (!isServer) yield break;` en tête de `OnCreateSequenced`.
- Les objets réseau sont créés côté serveur puis répliqués : le client reçoit un `SpawnMessage(assetId)` → `SpawnManager.SpawnFromDewDatabaseHandler` (`Dew.Core/SpawnManager.cs` l.75) → `DewResources.database.netObjectAssetIdToGuid[assetId]` → `GetNetworkedPrefab`. **Le client doit donc connaître le même assetId → même prefab**, d'où l'obligation que tous les joueurs aient le mod, dans la même version.
- `SpawnManager.Awake` n'enregistre les handlers que pour les assetIds déjà présents dans la base à ce moment-là. Les mods enregistrent les leurs eux-mêmes : `NetworkClient.RegisterSpawnHandler(assetId, …)` (`references/Yone/src/YoneNet.cs`), avec des assetIds fixes (Yone 34176801xx, Nasus 34175301xx, Ezreal 34175501xx). **Briar doit choisir sa propre plage unique.**
- SyncVars, Commands et ClientRpc du jeu sont générés par le **Mirror Weaver** à la compilation Unity (voir `GeneratedSyncVarSetter`, `SendCommandInternal` dans `DewPlayer.cs`).
  ⚠️ Une DLL de mod compilée avec `dotnet build` **ne passe pas par le Weaver** : `[SyncVar]`, `[Command]` et `[ClientRpc]` écrits dans le mod ne fonctionneront pas. Les mods utilisent des **NetworkMessage** maison avec sérialiseurs enregistrés à la main : `Writer<T>.write = …; Reader<T>.read = …;` puis `NetworkServer.SendToAll(msg)` / `NetworkClient.ReplaceHandler<T>(…)` (`references/Yone/src/YoneBasicAttackVfxReplication.cs` l.13-71). C'est vérifié dans le mod ; le « ne passe pas par le Weaver » est une déduction solide, pas un test.
- Visuels : joués des deux côtés. Dans Yone, l'exécution d'un sort joue animation, voix et VFX localement **avant** le test `if (!NetworkServer.active) yield break;`, puis la logique de dégâts ne tourne que sur le serveur (`Ai_Yone_SpiritCleave.Execute`).

---

## 3. Comment les mods Workshop de champions s'y prennent

Mods présents dans `C:\Games\Steam\steamapps\workshop\content\2444750\` :

| ID | Mod | Version | DLL | Assets |
|---|---|---|---|---|
| 3815783778 | Yone – The Unforgotten (`local.richie.yone`) | 1.0.24 | `YonePrototype.dll` (366 fichiers .cs) | 4 .glb, 820 png, 487 ogg, 198 json (83 Mo) |
| 3809437747 | Ezreal – The Prodigal Explorer (`local.richie.ezreal`) | 1.1.46 | `EzrealPrototype.dll` (290 .cs) | 8 .glb, 763 png, 674 ogg (76 Mo) |
| 3809325239 | Nasus – The Curator of the Sands (`local.richie.nasus`) | 1.0.105 | `NasusPrototype.dll` (344 .cs) | 10 .glb, 785 png, 566 ogg (85 Mo) |

**Écart** : il n'y a **pas de mod Ahri** dans le dossier Workshop (peut-être pas encore téléchargé, ou désabonné). Les 3 mods sont du même auteur avec la même architecture. Les noms internes (`com.openai.sod.*`, dossier `LocalLow/…/ShapeOfDreams_OpenAI_TravelerMods`) suggèrent un code largement généré par IA : très défensif, verbeux, beaucoup de rustines. À lire comme une **preuve que c'est faisable** et un catalogue des pièges, pas comme un modèle d'architecture. Notes détaillées : `references/<Mod>/NOTES.md`.

### 3.1 Pas d'asset bundles : modèles glTF chargés à l'exécution ✅
- Aucun `.bundle`/AssetBundle. Les modèles sont des **`.glb`** (glTF binaire) dans `assets/models/`, lus par un **parseur glTF maison** (`YoneGlbRuntimeModel.cs`, 4 500 lignes : JSON via Newtonsoft `JObject`, buffers, skin, `inverseBindMatrices`).
- Animations : les pistes glTF sont **échantillonnées à la main** chaque frame sur les transforms des os (`RuntimeClip`, `_nodes[i].localRotation = …`), **sans Animator Unity**. Des hooks (`YoneSkinAnimationHooks`) jouent le bon clip pour chaque sort.
- Matériaux : `Shader.Find("Universal Render Pipeline/Unlit")`, textures PNG.
- VFX LoL : re-simulés à partir de JSON + PNG (`assets/lol_vfx/`) par des dizaines de classes `YoneLolVfx*`.
- Sons : OGG chargés à l'exécution (`YoneMedia`).
- ⇒ **Aucune version de Unity n'est nécessaire** pour ces mods. En contrepartie, ils réimplémentent beaucoup de choses (skinning, animation, VFX) et n'utilisent pas le pipeline d'animation du jeu.
- ⚠️ Ces mods redistribuent des assets extraits de LoL (modèles, sons, textures). À ne pas reproduire tel quel (voir §4.6).

### 3.2 Enregistrement du héros (Yone ; les autres sont identiques) ✅
`references/Yone/src/YoneTravelerRegistry.cs` + `YoneFormalRegistry.cs` + `YoneRuntimeResourceCompatibility.cs` :
1. Attendre que `DewResources.database` existe.
2. Créer une racine `GameObject("YoneTraveler_RuntimeResources")` **inactive**, `HideAndDontSave`, `DontDestroyOnLoad` : les prefabs « runtime » vivent là, désactivés.
3. **Cloner un héros existant** : `Instantiate(Hero_Vesper)` (Yone, Nasus et Ezreal clonent tous Vesper) ; capturer les champs sérialisés de `Hero`, ajouter `Hero_Yone`, restaurer les champs, remplacer les références, détruire l'ancien composant `Hero_Vesper` (`CreateAndRegisterHero`, l.1422).
4. Attaque de base : cloner `Ai_Atk_VesperMace` (mêlée) ou `Ai_Atk_NachiaStaff` (Ezreal, distance) → `Ai_YoneAttack` ; `EntityAbility.attackAbilityPreset = new AssetRef<AttackTrigger>(At_YoneAttack)`.
5. `HeroSkill.loadoutQ/R/Trait/Movement = new AssetRef<SkillTrigger>[] { … }` avec leurs `St_Yone_*` (créés de la même façon). Les sorts « W/E » de LoL qui ne vont pas dans ces slots sont enregistrés comme **mémoires du pool commun** (`ConfigureCharacterSkill(skill, Rarity.Common, "", "W", excludeFromPool: false)`, `NasusTravelerRegistry.cs` l.1024, `EzrealTravelerRegistry.cs` l.934) : n'importe quel héros peut les trouver en partie. Pour Briar, il faudra **choisir** : W/E de LoL en mémoires communes, ou fusionnés dans Q/R/Identity/Movement.
6. Stats copiées d'un héros de même classe ; constellations (`cDestruction…`) ; `icon`, `mainColor` ; Skin par défaut (`Skin_Yone_Default`).
7. `NetworkIdentity` : `_assetId` forcé par réflexion à une valeur fixe, `sceneId = 0` (`ConfigureNetworkIdentity`).
8. `RegisterTypedResource(...)` : écrit `typeToGuid`, `nameToGuid`, `typeNameToType`, `typeAssemblyQualifiedNameToGuid`, `allGuids`, `netObjectAssetIdToGuid` dans `DewResources.database`.
9. Ajouter `Hero_Yone` à `Dew._allHeroes` (réflexion), et les étoiles à `_allStarTypes`.
10. Patcher `DewResources.Load/Preload/GetByType/GetByName/GetByShortTypeName/GetByGuid/GetNetworkedPrefab` pour servir ces objets (`YoneRuntimeResourceCompatibility.cs` l.38-44), plus `Dew.IsSkillIncludedInGame/IsGemIncludedInGame/IsStarIncludedInGame/IsSkinIncludedInGame` (l.65-71).

### 3.3 Patches Harmony utilisés (Yone, ~25 classes cibles) ✅
- Ressources/registre : `DewResources.*` (manuel), `DewGameContentSettings.Init`, `Dew.allHeroes` (getter), `DewProfile.Validate`, `DewProfileStats.Validate`, `DewPersistence.ApplyAchievementData`.
- Localisation : `DewLocalization.GetUIValue`, `TryGetUIValue`, getter `data`.
- Modèle : `EntityVisual.LoadModelLocal(EntityModel)` (finalizer), `CharacterModelDisplay.Setup` (aperçu lobby), `Accessory_AttachPoint.FindPointTransform`, `UI_SkinList_PreviewWindow.*`.
- Contrôles et ciblage : `ControlManager.*` (attaque au curseur, cast dans la direction du mouvement), `AbilityTrigger.IsTargetInRange`, `TriggerConfig.CheckRange`, `ActionCast.GetMoveDestinationRequiredDistance`.
- UI des constellations : `UI_Lobby_Constellations_StarList/StarItem.*`, `UI_StarIcon.Setup`.
- Réseau : `NetworkClient.RegisterMessageHandlers` (postfix pour enregistrer les handlers de messages), `GameSettingsManager.OnStartClient` (vérification de version).
- Compatibilité avec des objets du jeu : `Gem_L_ChaosApple.RevertSkill`, `Se_Curse_LossOfIdentity.Equip/Unequip`, `St_D_ParryMaster.RevertToDodge`, `Se_D_IceColdPresence.OnDestroyActor`…

Ces dizaines de patchs « compatibilité » montrent ce qui **casse** quand un héros n'a pas de vrai prefab Addressable : chaque système qui suppose un héros du jeu (gemmes, malédictions, succès, profil) doit être vérifié.

### 3.4 Gestion du multijoueur ✅
- assetIds fixes et identiques chez tous → mod requis chez tous.
- Messages réseau maison (`NetworkMessage` + `Writer<T>/Reader<T>` manuels) pour les VFX et l'attaque de base.
- **Vérification de version maison** : `YoneModVersionCheck` (patch de `GameSettingsManager.OnStartClient`) publie la liste `{modId, version}` de l'hôte dans les données personnalisées de la partie (clé `"local.richie::modVersions"`, écoutée via `ClientEvent_OnCustomDataChanged`) et affiche un avertissement si le client diffère. Le jeu, lui, ne vérifie rien (§0).
- Rechargement à chaud : `YoneHotReload*`, `YoneStaleGuard.IsStaleAssemblyCopy()` : chaque patch vérifie qu'il appartient à la copie la plus récente de l'assembly.

### 3.5 Version de Unity utilisée par ces mods
Aucune : ils ne contiennent aucun asset Unity sérialisé. **Pour notre propre pipeline avec asset bundles, la version doit être celle du jeu : 6000.0.77f1** (relevée dans `Player.log` : `Initialize engine version: 6000.0.77f1`).

### 3.6 Ce qu'on retient pour Briar
1. Reprendre la **stratégie de clonage** (§3.2) : c'est la seule voie connue qui fonctionne.
2. Faire beaucoup plus simple pour commencer : un seul fichier d'enregistrement, pas de VFX LoL re-simulés.
3. Préfixer et versionner nos GUIDs (`local.sodmodding.briar.hero.v1`) et choisir une plage d'assetIds unique (ex. `0x42524900`+n, « BRI »).
4. Prévoir dès le départ : rechargement (OnDestroy qui retire tout de la base et des listes), vérification de version hôte/client, `instance.isAlteringGameplay = true`.

---

## 4. Pipeline d'assets pour mon propre personnage

Deux options. Recommandation : **option B (asset bundle)**, parce que tu maîtrises Maya et Substance et qu'elle garde l'Animator Unity du jeu. On garde l'option A en secours.

### Option A : glTF à l'exécution (comme richie)
Export `.glb` depuis Maya (ou Blender) → chargé par un parseur maison. Pas de version de Unity requise, mais il faut écrire et maintenir skinning, animation et matériaux. Déconseillé, sauf si l'option B bloque.

### Option B : AssetBundle Unity ✅ (validé en jeu le 2026-12-12, étape 4)

**Vérifié en jeu (mannequin de test, `mods/Briar/BriarModel.cs`) :**
- Un bundle construit avec Unity 6000.0.77f1 + URP 17.0.4 (`tools/build-assets.ps1`) se charge avec `AssetBundle.LoadFromFile(mod.path + "/assets/briar.bundle")`.
- ✅ **Shader** : un matériau URP/Lit venant du bundle ne dessine **que son ombre** dans le jeu (passe couleur jamais exécutée par le rendu du jeu). Il faut utiliser le shader du jeu **`Dew/Dew Entity`** : on copie le matériau d'un héros (`M_Vesper_Body`) puis on y met notre `_BaseColor`/`_BaseMap`. Mêmes noms de propriétés qu'URP/Lit, plus `_CMBaseColor`, `_DissolveStrength`, `_FireStrength`, `_ColdStrength`... (effets du jeu).
- ✅ **Animator de Vesper** : sur l'objet `Model` (enfant du skin), **Humanoid** (`ArmoredKnightAvatar`), contrôleur `Base Controller`, clips de base `Idle, RunForward..., Ability, Stagger, Death` remplacés par `AnimatorOverrideController` (`EntityAnimation.InitAnimator`).
- ✅ **Retargeting** : en gardant le squelette de Vesper invisible et en recopiant sa pose humanoïde chaque frame (`HumanPoseHandler`), notre modèle joue toutes les animations du jeu.
- Le skin (`Skin_<Héros>_Default`) est le GameObject qui porte `EntityModel` ; `EntityModel.bodyRenderers` doit pointer vers nos renderers (flash d'impact, dissolution).
1. **Maya → FBX** : rig **Humanoid** compatible Mecanim (le jeu gère `animator.isHuman` pour les masques haut du corps, `EntityAnimation.cs` l.542/791). Échelle en unités Unity (1 m), Y vers le haut, avant = +Z. Une animation par FBX ou par take : idle, course (avant, et éventuellement diagonales : `EntityModel.runForwardClip`, `runForwardRightClip`…), attaque de base, Q, W, E, R, mort.
2. **Unity 6000.0.77f1** (même version que le jeu, à installer via Unity Hub, §6), projet **URP** (le jeu est en URP : `Unity.RenderPipelines.Universal.Runtime.dll`). Version du package URP : celle livrée par défaut avec 6000.0.77f1 ⚠️.
3. Import FBX : Rig = Humanoid, Avatar créé depuis ce modèle ; animations en Humanoid.
4. Matériaux : textures Substance (BaseColor/Normal/Mask). ⚠️ Les shaders d'un bundle doivent être compilés pour la même version de Unity/URP. Sinon, réassigner à l'exécution un shader du jeu (récupéré sur un matériau d'un héros existant, plus sûr que `Shader.Find`).
5. **Prefab** : racine `Briar_Model` avec `Animator` (Avatar + AnimatorController simple), `SkinnedMeshRenderer`, points d'attache (arme, VFX, barre de vie).
   Les composants du jeu (`EntityModel`…) ne sont pas disponibles dans un projet Unity vierge ⚠️. Deux solutions : a) ajouter `EntityModel` à l'exécution et le remplir par code ; b) mettre les DLL du jeu dans le projet Unity (localement seulement, jamais versionnées) pour pouvoir poser ces composants dans l'éditeur. Commencer par a).
6. Construire le bundle (script éditeur `BuildPipeline.BuildAssetBundles(..., BuildTarget.StandaloneWindows64)`), nommé par ex. `briar.bundle`, copié dans `mods/Briar/assets/`.
7. **Chargement dans le mod** : `AssetBundle.LoadFromFile(Path.Combine(mod.path, "assets/briar.bundle"))` dans `Awake`, `LoadAsset<GameObject>("Briar_Model")` ; à l'enregistrement du héros, remplacer le modèle du clone (`EntityVisual.model` / skin) par ce prefab ; `bundle.Unload(true)` dans `OnDestroy`.
8. Animations de compétences : ✅ fait autrement, voir §8.4 (patch de `EntityAnimation.ResolveAbilityClip`, sans passer par le réseau).

### 4.6 Assets de LoL (utilisés localement depuis le 2026-12-12)
- **Utilisé pour Briar** : `assets-source/briar.glb`, téléchargé par l'utilisateur sur modelviewer.lol (1 maillage, 152 os, 96 animations, 2 textures, **aucun effet visuel** : le site lit les effets à part dans les fichiers de LoL). Copié dans `unity/BriarAssets/Assets/LoL/`, importé par **glTFast 6.22.0**. Rien n'est versionné (`.gitignore` : `assets-source/`, `Assets/LoL/`, `*.glb`, `*.gltf`, `*.fbx`, `*.bundle`).
- Autres pistes : modèles, textures et animations de LoL sont dans les fichiers `.wad.client` du client LoL. Outils communautaires : **Obsidian** (explorateur et extracteur WAD), **lol2gltf** (conversion skn/skl/anm → glTF), puis import dans Maya ou Blender.
- Tout fichier extrait va dans `assets-source/` (ignoré par git). **Ne jamais versionner ni redistribuer d'assets Riot** dans ce dépôt. Pour une publication Workshop, vérifier d'abord les conditions de Riot (« Legal Jibber Jabber ») et de Lizard Smoothie (Modding Terms of Service) ; l'option la plus sûre reste un modèle fait main inspiré de Briar.

---

## 5. Sources de données pour les sorts de Briar (rien n'est récupéré maintenant)

| Source | Usage | Fiabilité |
|---|---|---|
| **Wiki LoL** (wiki.leagueoflegends.com, page Briar et « Briar/LoL ») | Chiffres, ratios, interactions, notes de patch | ✅ La plus fiable |
| **CommunityDragon** (raw.communitydragon.org, `game/data/characters/briar/briar.bin.json`) | Données brutes des sorts (`mSpell`, `DataValues`, `mEffectAmount`) | Brut, exact mais à interpréter |
| **Data Dragon** (ddragon.leagueoflegends.com, `champion/Briar.json`) | Noms, descriptions, icônes | Noms OK ; **chiffres souvent faux ou absents** |

Les valeurs LoL ne se transposent pas telles quelles : SoD a ses propres échelles (PV de base ~200-300, `ScalingValue` avec `adFactor`/`apFactor`). Prévoir une table de conversion et équilibrer en jeu, éventuellement via JSON Overrides.

---

## 6. Feuille de route pour le mod Briar (petites étapes testables)

Unity : **6000.0.77f1** installé le 2026-12-12 (Windows Build Support Mono). Nécessaire à partir de l'étape 4.

| # | Étape | Test de réussite |
|---|---|---|
| 0 | ✅ Setup + HelloMod (fait) | `[HelloMod] Loaded…` dans le log, commande `hellomod` |
| 1 | ✅ *Testé le 2026-12-12 : sélection dans le lobby + partie solo OK, déchargement propre, 0 exception ; écran de maîtrise bloqué au lancement corrigé (`BriarRewardFix`, confirmé). Reste : désactiver/réactiver sans redémarrer.* **Héros placeholder** : `Hero_Briar` cloné depuis `Hero_Vesper` (mêlée) avec les compétences de Vesper ; enregistrement dans `DewResources.database` + `Dew._allHeroes` ; nom localisé `Hero_Briar_Name` ; profil (patch `DewProfile.Validate`) ; skin par défaut ; nettoyage complet dans `OnDestroy`. | Briar apparaît dans la liste du lobby, on lance une partie solo avec, et désactiver puis réactiver le mod ne casse rien. |
| 2 | ✅ *Testé le 2026-12-12 : coups normaux et critiques (`Ai_Briar_Attack[_Crit]`) sur props et monstres, déchargement propre, 0 exception.* **Attaque de base** propre (`At_Briar_Attack` + `Ai_` cloné de `Ai_Atk_VesperMace`) | Coups et dégâts corrects dans le log |
| 3 | ✅ *Testé le 2026-12-12 (`mods/Briar/BriarQ.cs`, clone du souvenir commun Chomp) : bond, ~122 dégâts, étourdissement, -20 % armure, soin ; 0 exception.* **Premier sort (Q)** avec visuel temporaire (VFX existant du jeu) : `St_Briar_Q` + `Ai_Briar_Q`, ciblage `Target`, dégâts `ScalingValue`, cooldown | Sort lancé, cooldown affiché, dégâts appliqués côté serveur |
| 4 | ✅ *Validé le 2026-12-12 (mannequin visible et animé, après passage au shader `Dew/Dew Entity`) : projet `unity/BriarAssets` (mannequin humanoïde généré par `BriarBuild.cs`), `tools/build-assets.ps1`, `mods/Briar/BriarModel.cs` (corps de Vesper masqué, pose recopiée par retargeting humanoïde `HumanPoseHandler`).* **Valider le pipeline d'assets** : un cube ou mannequin animé en AssetBundle (Unity 6000.0.77f1) affiché comme modèle | Modèle visible dans le lobby et en jeu, animations idle et course |
| 5 | ⏳ *À faire. Décision en attente (§9.1) : où placer W et E.* **Autres sorts** : Identity (passif *Crimson Curse*), R (*Certain Death*), Movement, W/E | Chaque sort testé seul |
| 6 | 🟡 *En partie fait le 2026-12-12 : vrai modèle (`briar.glb` → glTFast → bundle), shader du jeu, animations propres (idle, course, mort, attaques A+B, Q Spell1_mid+Exit). Reste : course latérale/arrière, icônes, textes FR/EN, effets des sorts (§9.2). ✅ VFX des auto-attaques validés en jeu le 2026-12-13 (voir §9.2).* **Modèle et animations de Briar**, icônes, localisation FR/EN | Visuel final, animations synchronisées avec les sorts |
| 7 | **Co-op** : 2 PC (ou 2 instances), même version du mod ; vérification de version hôte/client par message réseau ; VFX répliqués | L'hôte et le client voient la même chose, sans erreur dans les 2 logs |
| 8 | 🟡 *Fait le 2026-12-13 (branche `feature/briar-loadout`, testé en jeu) : Mouvement au choix Flash / Ghost (sélecteur natif du lobby, FX LoL du Flash), 16 étoiles réservées à Briar (7 Destruction, 4 Life, 4 Imagination : objets et runes LoL ; Flexible : départ avec Blood Frenzy), code réutilisable dans `mods/Shared`. Reste : équilibrage, FX des étoiles et de Ghost, Flash en co-op (client).* Équilibrage (JSON Overrides possibles), étoiles de constellation, publication éventuelle | – |
| 9 | ✅ *Fait le 2026-12-13 (branche `feature/vfx-briar-w`, validé dans Unity et en jeu en solo) : **VFX du W** : lancement (`W_Frenzy_Activate`), apparition des dagues, traînées et impacts par animation de frénésie, lueur des dagues à chaque coup, onde au sol + flash sur les ennemis voisins, morsure du Snack. Réseau : `BriarFxMessage` (`BriarWVfx.cs`) + emplacements d’impact supplémentaires. Méthode et pièges : `docs/VFX_GUIDE.md` §8.2 et §11.* | Effets visibles en solo ; co-op à vérifier avec un ami |
| 10 | ✅ *Fait le 2026-12-13 (branche `feature/sfx-auto-attacks`, validé en jeu en solo) : **sons LoL** (`BriarSfx.cs`, bundle `briar_sfx.bundle` via `tools/build-sfx.ps1`). Auto-attaques : souffle au début du coup + impact en 5 couches (réseau via `fxHitMain`), sons de Vesper coupés. W : bond au lancement, lancement + chaînes au début de la frénésie, son de fin. Saignement du passif sans sons de retour du jeu (ticks infligés par `St_Briar_P`). Méthode : `docs/SFX_GUIDE.md`, table `docs/sfx/briar_sound_map.md`.* | Sons entendus au bon moment, volume suivant le curseur « Effets sonores » ; co-op à vérifier avec un ami |
| 11 | ✅ *Fait le 2026-12-14 (branche `feature/fx-briar-q`, validé dans Unity et en jeu en solo) : **VFX et sons du Q Head Rush** (`BriarQFx.cs`). Lancement : marque `Q_Tell` au centre de la cible (envoyée par l’hôte, `BriarFxMessage`) + son `q_cast` au début du clip `Spell1_MidExit`. Impact : `Q_Tar` au sol + `Q_Chest_Tar` sur la cible + son `q_impact`. Effets et sons de Chomp coupés à l’enregistrement. Générateur : clé `trail: ribbon` (traînées LoL). Test : `briar_q_fx`.* | Effets et sons au bon moment ; co-op à vérifier avec un ami |
| 12 | ✅ *Fait le 2026-12-14 en autonomie (branche `feature/briar-e`), **testé et validé en jeu en solo** le 2026-12-14 (charge en maintenant E, relâcher = cri). **E Chilling Scream** (`BriarE.cs`, `BriarEFx.cs`) : souvenir commun (Rare, W ou E, comme Blood Frenzy) ; étoile Flexible « Chilling Scream Starter » (17e étoile, assetId `0x42524920`) qui le donne en E au début de la partie, au niveau de l'étoile (comme « Blood Frenzy Starter ») ; réglage `alwaysStartWithE` (désactivé) pour le donner sans étoile. Charge par le `ChargingChannel` du jeu (clone du souvenir `St_E_StygianRush` / `Ai_E_StygianRush`) : maintenir la touche pour charger, cri au relâchement (`castOnButtonRelease = true`), relance automatique à 1 s ; pendant la charge : immobile, insensible aux contrôles, -35 % de dégâts subis, soins toutes les 0,25 s ; cri qui avance (19 m/s, 4 → 6 m, 3,8 m de large) : dégâts magiques selon la charge, ralentissement 80 % 0,5 s ; pleine charge : projection 5,75 m, contre un mur (`NavMesh.Raycast`) : dégâts bonus, projection en l'air, étourdissement 1,5 s. Met fin à Blood Frenzy. 8 VFX, 12 events sonores, 3 animations. Test : `briar_e_test`.* | Charge, soins, cri, projection et étourdissement contre un mur en jeu ; co-op à vérifier |
| 13 | ✅ *Fait le 2026-12-14 en autonomie (branche `feature/briar-r`), **testé et validé en jeu en solo** le 2026-12-14 (après corrections : gemme orientée, jets du dash arrêtés, marque sans disque gris) ; rapport `docs/reports/briar_r_REPORT.md` : **R Certain Death** (`BriarR.cs`, `BriarRFx.cs`, `BriarRCommands.cs`). Base : Q *Death Mark* de Shell (`St_Q_DeathMark` → `St_Briar_R`, projectile `Ai_Q_DeathMark_Projectile` → `Ai_Briar_R_Missile` qui s'arrête au premier ennemi, marque `Se_Q_DeathMark_Marked` → `Se_Briar_R_Mark`) ; pas de recast : `Ai_Briar_R` (clone de `Ai_Q_Fleche_Dash`) enchaîne marque, transformation 1,25 s insensible aux contrôles, bond `DispByTarget` qui accélère, explosion (dégâts magiques + « peur » = recul forcé + ralentissement), puis **Hématomanie** = frénésie du W (`BriarW.StartFrenzy` + `FrenzySource`). Animations `spell4_*` par nos `DewAnimationClip` (startAnim/endAnim du déclencheur + RPC). 17 fiches VFX, 14 sons. Tests : `briar_r_test`, `briar_r_reset`, `briar_r_fx`, `briar_r`.* | Lancer, toucher, bond, explosion, frénésie jusqu'à la mort de la proie ; co-op à vérifier |

### 6.1 Leçons du E (2026-12-14)
- **Sort chargé** : le jeu a tout le nécessaire, `ChargingChannelData` / `ChargingChannel` (`decompiled/Dew.Core/ChargingChannel.cs`) : canal serveur (bloque déplacement/attaque/sorts selon `canMove`), indicateur de visée échantillonné chez le joueur (`DewPlayer.StartSampleCastInfo`, RPC), **maintenir pour charger, relâcher pour lancer** : `castOnButtonRelease = true` (mode `ByButton` → `ByButtonRelease` si le sort a été lancé à la touche moins d’1 s avant ; l’option du jeu « cliquer pour lancer » repasse en 2e appui) ; sinon relance par un 2e appui si le trigger renvoie `castChannelOnSkillButtonPress => true` (`St_R_PrecisionShot`), jauge de charge (`setFillAmount`). `angleSpeedLimit` ≈ 0 fige la direction (LoL : direction choisie au lancement). ⚠️ Avec `completeWhenCast`, une relance appelle `OnCast` **puis** `OnComplete` : protéger par un drapeau.
- **Animation de sort maison** : un `DewAnimationClip` créé à l'exécution doit être trouvé par les clients : l'RPC d'animation l'envoie par GUID (`ILinkedByGuid.resourceId`, `NetworkReaderWriterExtensions.WriteDewAnimationClip`). Lui donner un `resourceId` à nous et l'inscrire (`BriarRegistry.MakeAnimClip` ; tables de noms seulement, pas `typeToGuid`, comme les skins : `NameOnly`).
- **Réduction des dégâts subis** : `entity.takenDamageProcessor.Add((ref DamageData d, Actor a, Entity t) => d = d.ApplyReduction(0.35f), priorité)`, à retirer à la fin.
- **Murs** : `NavMesh.Raycast(départ, arrivée, out hit, NavMesh.AllAreas)` (comme `Ai_Mon_LavaLand_BossInfernus_WallStunKnockback`) ; référence `UnityEngine.AIModule` ajoutée à `Briar.csproj`. Projection en l'air visuelle : `entity.Visual.KnockUp(KnockUpStrength.Normal, false)` (RPC du jeu).
- **assetIds** : les étoiles prennent `0x42524910 + n` et s'ajoutent à la fin : le E a pris `0x42524980/81` pour ne jamais les croiser.
- **Lancer le jeu hors de Steam** : l'exe se relance par Steam (`Restarting App`) et la 2e instance peut afficher « Another instance is already running ». Lancer avec `steam://rungameid/2444750`.

Conseils : une étape = un commit ; tester après chaque `deploy.ps1` avec `log.ps1 -Follow` ; préfixer tous les logs par `[Briar]`.

---

## 7. Fichiers clés à ouvrir (aide-mémoire)

| Sujet | Fichier |
|---|---|
| Chargeur de mods | `decompiled/Dew.Core/DewMod.cs`, `ModBehaviour.cs` |
| Liste des héros | `decompiled/Dew.Core/Dew.cs` (`InitAllTypeReferences` l.3660, `IsHeroIncludedInGame` l.3012) |
| Ressources | `decompiled/Dew.Core/DewResources.cs`, `DewInternal/DewResourceDatabase.cs` |
| Héros | `decompiled/Dew.Core/Hero.cs`, `HeroSkill.cs`, `Entity.cs`, `Actor.cs` |
| Compétences | `decompiled/Dew.Core/AbilityTrigger.cs`, `SkillTrigger.cs`, `AttackTrigger.cs`, `TriggerConfig.cs`, `AbilityInstance.cs`, `StandardProjectile.cs`, `ScalingValue.cs` |
| Réseau | `decompiled/Dew.Core/SpawnManager.cs`, `DewPlayer.cs` (`CmdSetHeroType`), `GameSettingsManager.cs` |
| Visuel | `decompiled/Dew.Core/EntityModel.cs`, `EntityVisual.cs`, `EntityAnimation.cs`, `DewAnimationClip.cs`, `Skin.cs`, `DewNetworkBehaviour.cs` (Fx*) |
| Lobby | `decompiled/Dew.UI/UI_Lobby_HeroList.cs`, `decompiled/Dew.Core/PlayLobbyManager.cs`, `DewProfile.cs` |
| Localisation | `decompiled/Dew.Core/DewLocalization.cs`, `DewInternal/PerLanguageLocalizationData.cs` |
| Exemple Lacerta | `decompiled/Dew.Contents/Hero_Lacerta.cs`, `At_Atk_LacertaRifle.cs`, `Ai_R_QuickTrigger*.cs`, `St_Q_IncendiaryRounds.cs` |
| Exemple mod | `references/Yone/src/YoneTravelerRegistry.cs`, `YoneRuntimeResourceCompatibility.cs`, `St_Yone_SpiritCleave.cs`, `Ai_Yone_SpiritCleave.cs`, `YoneBasicAttackVfxReplication.cs`, `YoneModVersionCheck.cs` |
| Mod Briar (notre code) | voir §8.2 |

---

## 8. Recette : ajouter un autre personnage (processus validé avec Briar)

Tout ce qui suit a été **vérifié en jeu** avec Briar (décembre 2026, jeu r.1.4.2.1_s). Pour un nouveau héros « X », copier `mods/Briar` et le projet Unity, puis suivre ces étapes dans l'ordre : chaque étape se teste en jeu avant la suivante.

### 8.1 Étapes
| # | Étape | Fichiers Briar à imiter | Test |
|---|---|---|---|
| 1 | Créer le mod : copier `mods/Briar` → `mods/X`, renommer `Briar` → `X` partout (classes, `about/metadata.json` : **nouvel `id`**, GUIDs `local.sodmodding.x.*`, **plage d'assetIds Mirror unique**, ex. `0x58000000+n`), logs préfixés `[X]` | tout le dossier | `build` sans erreur |
| 2 | Héros placeholder : cloner un héros du jeu de même rôle (`CloneAs<Hero_X>`), skin par défaut `Skin_X_Default`, inscription `DewResources.database` + `Dew._allHeroes`, entrées de profil, textes `Hero_X_Name/_Subtitle/_Description` | `Hero_Briar.cs`, `BriarRegistry.cs` (`CreateHero`, `CreateSkin`, `Register`, `EnsureProfileEntries`), `BriarPatches.cs` | X sélectionnable, partie solo OK |
| 3 | Attaque de base : cloner `At_`/`Ai_`/`Ai_..._Crit` d'un héros proche (`MeleeAttackInstance` mêlée, `AttackProjectile` distance), rebrancher `configs[0/1].spawnedInstanceRef`, puis `EntityAbility.attackAbilityPreset` | `BriarAttack.cs`, `BriarRegistry.CreateBasicAttack` | lignes `hit #…` dans le log, critiques compris |
| 4 | Sorts : chercher dans `decompiled/Dew.Contents` un sort du jeu au comportement proche (`St_`/`Ai_`), le cloner, réécrire la logique serveur dans notre `Ai_` en **gardant les noms de champs** du sort cloné (description et valeurs reprises automatiquement), `rarity = Character`, `excludeFromPool`, `type` (Normal/Ultimate), brancher sur `HeroSkill.loadoutQ/R/Trait/Movement`, ajouter à `Dew._allSkills` + profil + textes | `BriarQ.cs`, `BriarRegistry.CreateQ`, `BriarTexts.EnsureSkillTexts` | sort lancé, effets dans le log |
| 5 | Modèle : `.glb` (ou FBX) dans `unity/BriarAssets/Assets/LoL/` (non versionné) → prefab + clips dans le bundle par `BriarBuild.BuildBriarModel` → `tools/build-assets` | `BriarBuild.cs` (listes `BriarClips`, `JoinedClips`) | `Bundle built` dans le log Unity |
| 6 | Affichage : le mod remplace les renderers du skin cloné par le modèle, **convertit les matériaux vers le shader du jeu** et donne au modèle l'Animator du jeu | `BriarModel.cs` (`ApplyToSkin`, `ConvertMaterials`) | modèle visible (pas seulement son ombre) |
| 7 | Animations : clips de base dans `EntityModel` (idle/run/stagger/death/lobby), animations de sorts par `ResolveAbilityClip` (§8.4) | `BriarModel.ConfigureNativeClips`, `BriarAnimations.cs` | animations jouées à la bonne vitesse |
| 8 | Effets visuels, icônes, textes FR/EN, co-op | §9.2, étape 7 de §6 | – |

### 8.2 Carte du code Briar (ce qui est générique / spécifique)
| Fichier | Rôle | À adapter pour X |
|---|---|---|
| `BriarModBehaviour.cs` | point d'entrée : Harmony, bundle, enregistrement, commandes `briar_status/_dump/_model` | noms |
| `BriarRegistry.cs` | clonage (`CloneAs<T>` générique), inscription base de ressources, listes de types, profil, désinscription | constantes (noms, GUIDs, assetIds, héros/sorts sources) |
| `BriarPatches.cs` | `DewResources.LoadRaw/Preload`, filtres `IsHero/Skill/SkinIncludedInGame`, textes UI + sorts | préfixes `Hero_X`, `St_X`, textes |
| `BriarAttack.cs`, `BriarQ.cs` | classes du jeu propres au héros (`At_`, `Ai_`, `St_`) | entièrement spécifiques |
| `BriarModel.cs` | chargement du bundle, remplacement du modèle, conversion des matériaux, clips de base | noms de clips |
| `BriarAnimations.cs` | animations de sorts : table nom d'animation du jeu → clip du héros, durées imposées | table `Pick`, `FixedDuration` |
| `BriarRewardFix.cs` | rejoue l'écran de maîtrise bloqué au lancement | nom du héros |
| `BriarDump.cs` | diagnostics (structure d'un skin, état des modèles en jeu, propriétés du shader) | générique |
| `unity/.../Editor/BriarBuild.cs` | génération du prefab, des clips (boucles, fusions) et du bundle | `GlbPath`, listes de clips |
| `unity/.../Editor/BriarInspect.cs` | rapport d'import d'un `.glb` (taille, os, clips) | chemin du fichier |

> Si un 2e héros est réellement lancé : factoriser d'abord les parties génériques (`CloneAs`, `Register`, `ConvertMaterials`, patches de ressources) dans une petite bibliothèque partagée, pour ne pas dupliquer les patches Harmony entre deux mods.

### 8.3 Pièges vérifiés (à relire avant de commencer)
1. **Shader** : un matériau URP/Lit venant d'un bundle ne dessine que son ombre ; utiliser une copie du matériau d'un héros (`Dew/Dew Entity`) avec notre `_BaseMap`/`_BaseColor` (§4 option B).
2. **Liste des héros et des sorts** construite avant le chargement des mods : injecter dans `Dew._allHeroes`, `_allSkills`, `_allHeroSkills` (réflexion), retirer au déchargement.
3. **Profil** : `heroes`, `heroLoadouts` (5 entrées, `Validate_Imp`), `heroUnlockedStarSlots`, `heroEquippedAccs`, `heroSelectedSkins`, `receivedLevelUpRewards`, `skills[St_...]`, `profileStats.heroes`, **et `preferredGameSettings[*].heroSelectedLoadoutIndex`** (sinon `KeyNotFoundException` au clic dans le lobby).
4. **Whitelists** du profil de build : patcher `Dew.IsHeroIncludedInGame`, `IsSkillIncludedInGame` (sinon le sort disparaît du loadout), `IsSkinIncludedInGame`.
5. **AssetRef** : un `new AssetRef<T>(obj)` exige que `obj` soit déjà inscrit dans la base (`GetGuidOfAsset`) : enregistrer les objets **avant** de les référencer.
6. **Champs `internal`** de `TriggerConfig` (`_cooldownTime`…) : utiliser les propriétés publiques (`cooldownTime`).
7. **Animator** : le jeu prend `model.GetComponentInChildren<Animator>()` ; mettre le nôtre en premier enfant et supprimer celui du héros cloné.
8. **Durée des animations de sorts** : le jeu étire chaque clip sur la durée de son animation d'origine (attaque de Vesper 1,2 s, Chomp 0,5 s). Fusionner les clips enchaînés dans LoL (A+B) et imposer une durée si besoin (`FixedDuration`).
9. **Rechargement du mod** : une nouvelle copie de l'assembly arrive avant la destruction de l'ancienne ; libérer l'ancien bundle avant de recharger (`BriarModel.Load`).
10. **Écran de maîtrise au lancement** (§1.4) : `BriarRewardFix`.
11. **Coexistence** avec les mods de richie (Yone/Nasus/Ezreal) : ils clonent aussi Vesper et patchent les mêmes méthodes ; nos patchs ne répondent qu'à nos propres GUIDs/noms. Leur bruit au démarrage (`GetByShortTypeName failed with name: Se_Star_Yone_…`) n'est pas un problème.
12. **PowerShell** : scripts bloqués par défaut sous Windows → `tools\*.cmd`. Dans les scripts, éviter les noms de fonctions qui sont des alias (`R`, `rd`…) et écrire les fichiers en UTF-8 (`[IO.File]::WriteAllText(..., UTF8Encoding($false))`), sinon les accents sont abîmés.

### 8.3 bis Réutiliser un sort et une frénésie (R, 2026-12-14)
- **Deux états de frénésie indépendants** (`BriarW`, depuis 2026-12-14, validé en jeu en solo) : par héros, `HeroFrenzy` contient `w` (Blood Frenzy) et `r` (Hématomanie), chacun un `FrenzyState` (sa `FrenzySource`, son minuteur `endTime`, son dernier coup, son bonus propre `extra`, `snackUsed`). `StartFrenzy(hero, FrenzySource, cible)` démarre l’un sans toucher à l’autre (un 2e W est refusé, un 2e R remplace le premier) ; `EndBloodFrenzy` / `EndHematomania` en terminent un, `End` les deux (E). Partagé tant qu’au moins un est actif, **une seule fois** : bonus de vitesse de Blood Frenzy (niveau le plus haut des deux), dégâts des attaques, zone, poursuite forcée (cible prioritaire = proie du R, rayon = le plus grand), relais des essences vers `Main` (W sinon R). Propre au W : 5 s, fin sans ennemi proche (seulement sans Hématomanie), Snack Attack une fois par lancement (`LockSnack` : 0 charge + recharge sur la config 1, synchronisées par le jeu). Propre au R : proie, vol de vie, armure/vitesse (`extraBonus`), fin à la mort de la proie, `idleTimeout`, `hematomaniaMaxDuration`. État vu par les clients : `St_Briar_W.currentConfigIndex` et `St_Briar_R.currentConfigIndex == 2` (`IsFrenzied`, `AnimModeOf`) ; `briar_frenzy` affiche les deux en direct.
- **Effet en vol qui disparaît net** : `DewEffect.Stop` ne fait qu’arrêter l’émission (les particules vivantes restent). Pour un projectile, ajouter `FxShrinkOnStop` (un `IEffectComponent` du mod) à l’effet posé par `AddNetworkedEffect` : à l’arrêt, il quitte le projectile, rétrécit (échelle `Hierarchy` du générateur) puis s’efface. Utilisé par le projectile du R.
- **Bouclier interdit sur un héros** : tous les boucliers du jeu passent par `Actor.ProcessShieldAmount`, `ShieldEffect.AddAmount` ou le setter `ShieldEffect.amount` ; les trois sont patchés dans `BriarNoShield.cs` (le bouclier affiché est la somme synchronisée `EntityStatus.currentShield`).
- **Entités frappables mais non ennemies** : Jonas (`PropEnt_Merchant_Jonas`) a une relation non ennemie ; un ciblage automatique qui filtre sur `EntityRelation.Enemy` doit l’ajouter à part (voir `BriarW.FindJonas`). Faire apparaître un décor comme le jeu : `Dew.SpawnEntity(prefab, pos, rot, null, DewPlayer.environment, ambientLevel)` (`RoomProps`).
- **Désactiver un sort selon son état** : surcharger `CanBeCast`/`CanBeReserved` (`currentConfigIndex` est une SyncVar du jeu, l'interface des clients suit).
- **Temps de lancement natif** : `TriggerConfig.channel = new TriggerChannelData { duration, blockedActions }`, `startAnim` joué au début, `endAnim` à la fin, `unstoppableWhileCasting`.
- **Projectile** : cloner un `StandardProjectile` du jeu, régler `mode`, `endDistance`, `collisionRadius`, `initialSpeed` dans le `beforePrepare` de `CreateAbilityInstance` ; `OnEntity` / `OnComplete` côté serveur ; `effectOnFly` = effet réseau gratuit.
- **Animation par code** : un `DewAnimationClip` à nous, enregistré par GUID (`resourceId` + `Register(..., typeof(DewAnimationClip))`, jamais dans les tables de types : `NameOnly`), joué par `PlayAbilityAnimation` (RPC du jeu).

### 8.4 Animations : comment c'est branché (vérifié)
- **Clips de base** : `EntityModel.idle`, `runForwardClip`…`runForwardLeftClip` (locomotion 8 directions), `stagger`, `death`, `lobby` (doit boucler). Appliqués par le jeu dans `EntityAnimation.SetupModel` via un `AnimatorOverrideController` du contrôleur du jeu (`Base Controller`, donné à notre Animator).
- **Animations de sorts** : le serveur envoie un `DewAnimationClip` par RPC ; chaque machine le résout dans `EntityAnimation.ResolveAbilityClip`. Notre postfix y renvoie une copie dont les `entries[i].rawClip` sont nos clips (`trimRange` = clip entier, `duration` = celle du jeu ou imposée). Purement local, rien à synchroniser.
- Noms d'animations du jeu vus pour Briar : `newAtk` (attaque de Vesper, 2 entrées, 1,2 s), `animVesperMaceCritSwingStart` (0,5 s) / `...CritSwingEnd` (1,2 s), `animChomp` (0,5 s). Les nouveaux noms apparaissent dans le log (`Ability animation '…' -> Briar: …`) pour compléter la table.

---

## 9. Briar : ce qui reste ouvert (à reprendre en priorité)

### 9.1 Décision en attente : placement de W et E
Un Traveler n'a que **Q, R, Identité, Mouvement** ; W/E sont des souvenirs ramassés en partie. Options proposées à l'utilisateur (pas encore tranché) :
1. **W *Blood Frenzy* sur Mouvement** (bond + frénésie), **E en souvenir commun** *(recommandé)* ;
2. W et E en souvenirs communs, dash simple sur Mouvement ;
3. frénésie fusionnée dans R et l'Identité, E en souvenir commun, dash simple.
Dans tous les cas : Identité = *Crimson Curse* (saignement + soin bonifié à vie basse), R = *Certain Death* (clips `spell4_*`). Ordre proposé : Identité → R → Mouvement/W → E.

### 9.2 Effets visuels (VFX)
- ✅ **Auto-attaques validées en jeu le 2026-12-13** : un FX complet par animation d’attaque (`Attack1_AB`, `Attack2_AB`, critique), recréés depuis les définitions LoL (`skin0.py`, PNG, maillages `.scb`) ; détail et méthode dans **`docs/VFX_GUIDE.md`** et `docs/vfx/`.
- Chaîne : `tools/LolVfx` (fiche à partir du `.py`) → fiche `docs/vfx/<effet>.md` (source de vérité) → `tools/build-vfx.ps1` (prefabs, scène `VFX_Preview`, captures, `briar_vfx.bundle`) → `mods/Briar/BriarVfx.cs`.
- **Suite, même méthode** : un FX pour la frénésie (W), puis un FX par sort (Q, R…), quand les sorts seront faits.

### 9.3 Petits restes
- Course latérale/arrière (même clip que la course avant pour l'instant) ; 3e variante d'attaque `Attack3_AB` inutilisée (l'attaque de Vesper n'a que 2 entrées) ; icônes du héros et des sorts ; textes FR/EN ; désactivation/réactivation du mod sans redémarrer ; co-op (étape 7).
- **Bug connu (2026-12-12, cause non trouvée)** : après une partie avec un autre héros (Nasus) puis retour au lobby, l'entrée Briar de la liste avait un héros `null` (`UI_Lobby_HeroList_Item.Start` NRE à `hero.asset`), donc croix rouge et clic impossible ; un redémarrage du jeu réglait le problème. Parade : `BriarRegistry.Verify` à chaque chargement de scène (journalise `Self-check (...): missing ...` et répare). **À la prochaine occurrence, lire cette ligne du log pour trouver la cause.**
