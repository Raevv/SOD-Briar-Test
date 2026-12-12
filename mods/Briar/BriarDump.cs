using System.Linq;
using System.Text;
using UnityEngine;

namespace BriarMod
{
    // Diagnostics for step 4: describes a stock skin (EntityModel) so we know what our own model must provide.
    internal static class BriarDump
    {
        public static void DumpSkin(string skinName)
        {
            Skin skin = DewResources.GetByName<Skin>(skinName);
            if (skin == null) { BriarLog.Warn("dump: skin not found: " + skinName); return; }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"=== dump {skinName} (root '{skin.name}', layer {skin.gameObject.layer})");
            sb.AppendLine("components on root: " + string.Join(", ", skin.GetComponents<Component>().Select(c => c.GetType().Name)));

            EntityModel model = skin.GetComponent<EntityModel>();
            if (model != null)
            {
                sb.AppendLine($"EntityModel: locomotion={model.locomotion}, walkSpeed={model.walkAnimationSpeed}, deathBehavior={model.deathBehavior}, " +
                              $"bodyRenderers={model.bodyRenderers?.Length}, healthBar={(model.healthBarPosition ? Path(model.healthBarPosition, skin.transform) : "-")}, " +
                              $"idle={model.idle.clip?.name}, runForward={model.runForwardClip?.name}");
            }

            foreach (Animator a in skin.GetComponentsInChildren<Animator>(true))
            {
                sb.AppendLine($"Animator at '{Path(a.transform, skin.transform)}': isHuman={a.isHuman}, avatar={(a.avatar ? a.avatar.name + (a.avatar.isHuman ? " (human)" : " (generic)") : "none")}, " +
                              $"controller={(a.runtimeAnimatorController ? a.runtimeAnimatorController.name : "none")}, applyRootMotion={a.applyRootMotion}, culling={a.cullingMode}");
                if (a.runtimeAnimatorController != null)
                    sb.AppendLine("  base clips: " + string.Join(", ", a.runtimeAnimatorController.animationClips.Select(c => c ? c.name : "null").Distinct()));
                if (a.isHuman)
                {
                    foreach (HumanBodyBones b in new[] { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Head, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftFoot })
                    {
                        Transform t = a.GetBoneTransform(b);
                        sb.AppendLine($"  bone {b}: {(t ? Path(t, skin.transform) : "-")}");
                    }
                }
            }

            foreach (Renderer r in skin.GetComponentsInChildren<Renderer>(true))
            {
                string mats = string.Join(" | ", r.sharedMaterials.Where(m => m).Select(m => $"{m.name} [{(m.shader ? m.shader.name : "no shader")}]"));
                string bones = r is SkinnedMeshRenderer smr ? $", bones={smr.bones?.Length}, rootBone={(smr.rootBone ? smr.rootBone.name : "-")}, verts={(smr.sharedMesh ? smr.sharedMesh.vertexCount : 0)}" : "";
                sb.AppendLine($"Renderer {r.GetType().Name} '{Path(r.transform, skin.transform)}' enabled={r.enabled}{bones}: {mats}");
            }

            sb.AppendLine("hierarchy (depth <= 3):");
            AppendHierarchy(sb, skin.transform, 0, 3);
            BriarLog.Info(sb.ToString());
        }

        // Live state of every instance of our model in the scene (lobby display, hero in game...).
        public static void DumpLiveModels()
        {
            StringBuilder sb = new StringBuilder("=== live models\n");
            Transform[] all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int n = 0;
            foreach (Transform t in all.Where(x => System.Array.IndexOf(BriarModel.ModelNames, x.name) >= 0))
            {
                n++;
                Renderer[] rs = t.GetComponentsInChildren<Renderer>(true);
                Renderer r0 = rs.FirstOrDefault();
                BriarPoseMirror mirror = t.GetComponent<BriarPoseMirror>();
                Transform hips = t.Find("Armature/Hips");
                sb.AppendLine($"#{n} '{Path(t, t.root)}' (root '{t.root.name}') active={t.gameObject.activeInHierarchy}, layer={t.gameObject.layer}, " +
                              $"pos={t.position}, lossyScale={t.lossyScale}, hips={(hips ? hips.position.ToString() : "-")}, " +
                              $"mirror={(mirror ? (mirror.enabled ? "on" : "off") : "none")}");
                sb.AppendLine($"   renderers={rs.Length}, enabled={rs.Count(r => r.enabled)}, visible={rs.Count(r => r.isVisible)}, " +
                              $"r0: bounds={(r0 ? r0.bounds.ToString() : "-")}, layer={(r0 ? r0.gameObject.layer : -1)}, " +
                              $"mat={(r0 && r0.sharedMaterial ? r0.sharedMaterial.name : "null")}, shader={(r0 && r0.sharedMaterial ? r0.sharedMaterial.shader.name + " supported=" + r0.sharedMaterial.shader.isSupported : "-")}");
                Renderer sibling = t.parent != null ? t.parent.GetComponentsInChildren<Renderer>(true).FirstOrDefault(r => !rs.Contains(r)) : null;
                if (sibling) sb.AppendLine($"   other renderer next to it: '{sibling.name}' layer={sibling.gameObject.layer} enabled={sibling.enabled} visible={sibling.isVisible}");
            }
            if (n == 0) sb.AppendLine("no instance of our model in the scene");

            // The game's character shader: what our materials should probably use.
            Skin vesper = DewResources.GetByName<Skin>(BriarRegistry.SourceSkinName);
            Material body = vesper ? vesper.GetComponentsInChildren<SkinnedMeshRenderer>(true).Select(r => r.sharedMaterial).FirstOrDefault(m => m) : null;
            if (body)
            {
                Shader s = body.shader;
                sb.Append($"game material {body.name}, shader {s.name}, layer of Vesper body={vesper.GetComponentInChildren<SkinnedMeshRenderer>(true).gameObject.layer}, properties: ");
                for (int i = 0; i < s.GetPropertyCount(); i++)
                {
                    string p = s.GetPropertyName(i);
                    UnityEngine.Rendering.ShaderPropertyType type = s.GetPropertyType(i);
                    string val = type == UnityEngine.Rendering.ShaderPropertyType.Color ? body.GetColor(p).ToString()
                               : type == UnityEngine.Rendering.ShaderPropertyType.Texture ? (body.GetTexture(p) ? body.GetTexture(p).name : "none")
                               : type == UnityEngine.Rendering.ShaderPropertyType.Float || type == UnityEngine.Rendering.ShaderPropertyType.Range ? body.GetFloat(p).ToString("0.###") : type.ToString();
                    sb.Append($"{p}={val}; ");
                }
                sb.AppendLine();
                sb.AppendLine("keywords: " + string.Join(" ", body.shaderKeywords));
            }
            BriarLog.Info(sb.ToString());
        }

        private static void AppendHierarchy(StringBuilder sb, Transform t, int depth, int max)
        {
            sb.AppendLine(new string(' ', depth * 2) + "- " + t.name + $" (scale {t.localScale.x:0.##})");
            if (depth >= max) return;
            foreach (Transform c in t) AppendHierarchy(sb, c, depth + 1, max);
        }

        private static string Path(Transform t, Transform root)
        {
            string p = t.name;
            while (t.parent != null && t != root) { t = t.parent; if (t == root) break; p = t.name + "/" + p; }
            return p;
        }
    }
}
