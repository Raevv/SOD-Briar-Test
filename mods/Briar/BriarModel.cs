using System.IO;
using System.Linq;
using UnityEngine;

namespace BriarMod
{
    // Step 4: Briar's own model, built in Unity 6000.0.77f1 (unity/BriarAssets, tools/build-assets.ps1)
    // and loaded from mods/Briar/assets/briar.bundle.
    //
    // Approach: the cloned Vesper skin keeps its skeleton, Animator and every game reference (health bar,
    // VFX attach points...), but its renderers are removed. Our model is added next to it and, every frame,
    // copies the Vesper skeleton's humanoid pose (HumanPoseHandler = Unity's humanoid retargeting).
    // So the game's own animations (idle, run, attacks, Chomp...) play on our model for free.
    internal static class BriarModel
    {
        public const string BundleFile = "assets/briar.bundle";
        public const string ModelAsset = "Briar_TestModel";

        private static AssetBundle _bundle;
        public static Avatar ModelAvatar { get; private set; }

        public static bool Load(string modPath)
        {
            if (_bundle != null) return true;
            string path = Path.Combine(modPath, BundleFile);
            if (!File.Exists(path)) { BriarLog.Warn("No model bundle at " + path + ": keeping Vesper's body."); return false; }
            // On a mod reload, the previous copy of this assembly may still hold the bundle (its OnDestroy
            // runs at the end of the frame): Unity refuses to load the same bundle twice, so free it first.
            foreach (AssetBundle loaded in AssetBundle.GetAllLoadedAssetBundles().ToList())
            {
                if (loaded != null && loaded.name == "briar.bundle" || loaded != null && loaded.GetAllAssetNames().Any(n => n.EndsWith("briar_testmodel.prefab")))
                {
                    BriarLog.Info("Unloading a previous copy of the bundle (mod reload)");
                    loaded.Unload(true);
                }
            }
            _bundle = AssetBundle.LoadFromFile(path);
            if (_bundle == null) { BriarLog.Error("AssetBundle.LoadFromFile failed: " + path); return false; }
            BriarLog.Info("Bundle loaded: " + string.Join(", ", _bundle.GetAllAssetNames()));
            return true;
        }

        public static void Unload()
        {
            if (_bundle != null) _bundle.Unload(true); // also destroys objects loaded from it
            _bundle = null;
            ModelAvatar = null;
        }

        // Our materials -> copies of the game's character material, keeping our color and base texture.
        // Property names are shared with URP/Lit (_BaseColor, _BaseMap, _Smoothness...), checked with briar_model.
        private static int ConvertMaterials(Renderer[] renderers, Material gameMat)
        {
            if (gameMat == null) return 0;
            System.Collections.Generic.Dictionary<Material, Material> done = new System.Collections.Generic.Dictionary<Material, Material>();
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

        // Replaces the visible body of a (cloned, inactive) skin by our model.
        public static void ApplyToSkin(Skin skin)
        {
            if (_bundle == null) return;
            GameObject prefab = _bundle.LoadAsset<GameObject>(ModelAsset);
            if (prefab == null) { BriarLog.Error("Bundle has no " + ModelAsset); return; }

            EntityModel model = skin.GetComponent<EntityModel>();
            Animator source = skin.GetComponentInChildren<Animator>(true);

            // 1. Our model, as a child of the skin root.
            GameObject ours = Object.Instantiate(prefab, skin.transform, false);
            ours.name = ModelAsset;
            Animator ourAnimator = ours.GetComponent<Animator>();
            ModelAvatar = ourAnimator != null ? ourAnimator.avatar : null;
            // The game uses model.GetComponentInChildren<Animator>(): there must be only Vesper's.
            if (ourAnimator != null) Object.DestroyImmediate(ourAnimator);
            Renderer[] ourRenderers = ours.GetComponentsInChildren<Renderer>(true);

            // 2. Materials: the game draws characters with its own shader "Dew/Dew Entity" (a URP-Lit-like shader
            //    with the same property names + dissolve/burn/freeze effects). Our URP/Lit materials only got
            //    their shadow drawn in game, not their color. So every material of ours becomes a copy of
            //    Vesper's body material (game shader) with our color/texture.
            Material gameMat = skin.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                .Where(r => !ourRenderers.Contains(r)).Select(r => r.sharedMaterial).FirstOrDefault(m => m != null);
            int converted = ConvertMaterials(ourRenderers, gameMat);

            // 3. Remove Vesper's body and weapon meshes (keep particles/trails: they are VFX).
            int removed = 0;
            foreach (Renderer r in skin.GetComponentsInChildren<Renderer>(true))
            {
                if (ourRenderers.Contains(r)) continue;
                if (r is SkinnedMeshRenderer || r is MeshRenderer)
                {
                    Object.DestroyImmediate(r);
                    removed++;
                }
            }
            if (model != null) model.bodyRenderers = ourRenderers; // hit flash, dissolve on death...

            // 4. Animation: copy the humanoid pose of Vesper's (now invisible) skeleton every frame.
            bool canRetarget = source != null && source.isHuman && ModelAvatar != null && ModelAvatar.isHuman;
            if (canRetarget) ours.AddComponent<BriarPoseMirror>();
            BriarLog.Info($"Model applied to {skin.name}: {ourRenderers.Length} renderers, {converted} materials -> {(gameMat ? gameMat.shader.name : "NO game material found")}, {removed} Vesper renderers removed, " +
                          $"retarget={(canRetarget ? "humanoid" : "NO (source isHuman=" + (source != null && source.isHuman) + ")")}");
        }
    }

    // On our model instance: follows the pose of the game's Animator (Vesper's skeleton) via humanoid retargeting.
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
            // GetHumanPose expresses the body in the source root's space; keep our root aligned with it.
            transform.SetPositionAndRotation(_source.transform.position, _source.transform.rotation);
        }

        private void OnDestroy()
        {
            _from?.Dispose();
            _to?.Dispose();
        }
    }
}
