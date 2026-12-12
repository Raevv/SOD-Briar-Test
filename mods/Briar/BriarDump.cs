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
