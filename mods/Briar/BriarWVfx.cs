// VFX of the W Blood Frenzy / Snack Attack (docs/vfx: W_*, Z_Frenzy_*, BA_Frenzy_*), seen by every player.
//  - Server events (cast, frenzy zone, cleaved enemies, Snack Attack): the host plays the effect and sends it to every
//    remote client with BriarFxMessage (custom NetworkMessage, hand-registered Writer/Reader like BriarNet).
//  - Frenzy look (every machine, local): daggers appearing when the frenzy starts (BriarW.ClientTick, synced state),
//    and a glow on both daggers at each frenzied attack (BriarVfx.PlayAttack), on Briar's hand bones. Briar only.
//  - Frenzied attacks: trail by animation (BriarVfx.PlayAttack, every machine) and impact through extra hit slots of
//    the attack prefab (BriarVfx.AddFrenzyHitSlots, played by the server like the normal impact).
using System.Collections.Generic;
using System.Linq;
using Mirror;
using UnityEngine;

namespace BriarMod
{
    public struct BriarFxMessage : NetworkMessage
    {
        public string effect;
        public uint parent;      // netId of the entity the effect follows (0 = stays in the world)
        public Vector3 position;
        public Quaternion rotation;
        public float speed;      // > 0: the effect moves forward (rotation) at this speed (m/s)... (E Chilling Scream missile)
        public float distance;   // ... over this distance, then stops emitting
    }

    internal static class BriarWVfx
    {
        public const string Cast = "Briar_Base_W_Frenzy_Activate";
        public const string Zone = "Briar_Base_W_Frenzy_AoE", ZoneChild = "Briar_Base_W_Frenzy_AoE_ChildParticle";
        public const string Cleaved = "Briar_Base_W_AoE_Tar";
        public const string Snack = "Briar_Base_W_Bite_Tar";
        public const string DaggersSpawn = "Briar_Base_Z_Frenzy_Daggers_Spawn";
        public static readonly (string effect, string bone)[] Daggers =
        {
            ("Briar_Base_Z_Frenzy_Daggers", "R_Hand"), ("Briar_Base_Z_Frenzy_DaggersL", "L_Hand"),
        };

        private static NetworkConnection _handlerFor;
        private static int _logs;

        static BriarWVfx()
        {
            Writer<BriarFxMessage>.write = (w, m) =>
            {
                w.WriteString(m.effect); w.WriteUInt(m.parent); w.WriteVector3(m.position); w.WriteQuaternion(m.rotation);
                w.WriteFloat(m.speed); w.WriteFloat(m.distance);
            };
            Reader<BriarFxMessage>.read = r => new BriarFxMessage
            {
                effect = r.ReadString(), parent = r.ReadUInt(), position = r.ReadVector3(), rotation = r.ReadQuaternion(),
                speed = r.ReadFloat(), distance = r.ReadFloat()
            };
        }

        // Client side: (re)register the handler for each new connection (Mirror clears handlers on shutdown).
        public static void Tick()
        {
            if (NetworkClient.active && NetworkClient.connection != null && _handlerFor != NetworkClient.connection)
            {
                NetworkClient.ReplaceHandler<BriarFxMessage>(OnMessage, requireAuthentication: false);
                _handlerFor = NetworkClient.connection;
            }
        }

        // ---------------------------------------------------------------- server events

        public static void OnCast(Hero hero) => Broadcast(Cast, hero.position, hero.transform.rotation, hero);

        // Every frenzied main hit: shock wave on the ground under the target.
        public static void OnZone(Hero hero, Entity target)
        {
            Quaternion rot = Facing(target.position, hero.position);
            Broadcast(Zone, target.position, rot, null);
            Broadcast(ZoneChild, target.position, rot, null);
        }

        public static void OnCleaved(Hero hero, Entity e) => Broadcast(Cleaved, Center(e), Facing(e.position, hero.position), null);

        public static void OnSnack(Hero hero, Entity target) => Broadcast(Snack, Center(target), Facing(target.position, hero.position), null);

        internal static Vector3 Center(Entity e) => e.Visual != null ? e.Visual.GetCenterPosition() : e.position + Vector3.up * 0.9f;

        // Rotation of an effect on 'at' that faces 'from' (sheets: "target" effects face Briar).
        internal static Quaternion Facing(Vector3 at, Vector3 from)
        {
            Vector3 d = from - at; d.y = 0f;
            return d.sqrMagnitude > 1e-4f ? Quaternion.LookRotation(d) : Quaternion.identity;
        }

        // Host: plays it here and sends it to every ready remote client.
        // Effect name conventions (E Chilling Scream): "<effect>#<tag>" = same VFX, the tag only picks other sounds
        // (BriarSfx.FxSounds); "-<effect>" = stop the running copies of <effect> on 'parent' (they fade out).
        // speed > 0: the effect moves forward along 'rot' at 'speed' m/s for 'distance' m (missile), every machine.
        internal static void Broadcast(string effect, Vector3 pos, Quaternion rot, Entity parent, float speed = 0f, float distance = 0f)
        {
            if (!NetworkServer.active) return;
            Play(effect, pos, rot, parent, speed, distance);
            var msg = new BriarFxMessage { effect = effect, parent = parent != null ? parent.netId : 0u, position = pos, rotation = rot, speed = speed, distance = distance };
            int sent = 0;
            foreach (KeyValuePair<int, NetworkConnectionToClient> kv in NetworkServer.connections)
            {
                NetworkConnectionToClient conn = kv.Value;
                if (conn == null || conn is LocalConnectionToClient || !conn.isReady) continue;
                conn.Send(msg);
                sent++;
            }
            if (_logs++ < 40) BriarLog.Info($"FX {effect} at {pos} (follows {(parent != null ? parent.GetType().Name : "nothing")}{(speed > 0f ? $", moves {distance:0.0}m at {speed:0}m/s" : "")}), sent to {sent} client(s)");
        }

        private static void OnMessage(BriarFxMessage m)
        {
            if (NetworkServer.active) return; // the host already played it
            Entity parent = null;
            if (m.parent != 0 && NetworkClient.spawned.TryGetValue(m.parent, out NetworkIdentity id) && id != null) parent = id.GetComponent<Entity>();
            Play(m.effect, m.position, m.rotation, parent, m.speed, m.distance);
            if (_logs++ < 40) BriarLog.Info($"FX {m.effect} received from the host");
        }

        // Running copies that can be stopped ("-<effect>"), per (effect, parent).
        private static readonly List<(string effect, Entity parent, GameObject go)> Running = new List<(string, Entity, GameObject)>();

        private static void Play(string effect, Vector3 pos, Quaternion rot, Entity parent, float speed = 0f, float distance = 0f)
        {
            if (effect.StartsWith("-")) { Stop(effect.Substring(1), parent); return; }
            if (effect == BriarRFx.AoE) BriarRFx.Clear(); // R landed: the dash jets end (every machine)
            string vfx = effect.Split('#')[0];
            try
            {
                if (speed > 0f)
                {
                    var mover = new GameObject("Briar_FxMover_" + vfx);
                    mover.transform.SetPositionAndRotation(pos, rot);
                    GameObject go = BriarVfx.Play(vfx, pos, rot, mover.transform);
                    mover.AddComponent<FxMover>().Init(speed, distance, go);
                }
                else
                {
                    GameObject go = BriarVfx.Play(vfx, pos, rot, parent != null ? parent.transform : null);
                    if (go != null && parent != null)
                    {
                        Running.RemoveAll(r => r.go == null);
                        Running.Add((vfx, parent, go));
                    }
                }
            }
            catch (System.Exception e) { BriarLog.Error("FX " + effect + " failed", e); }
            BriarSfx.OnFx(effect, parent); // sounds that go with this effect (host and every client)
        }

        private static void Stop(string effect, Entity parent)
        {
            int n = 0;
            foreach (var r in Running)
            {
                if (r.go == null || r.effect != effect || r.parent != parent) continue;
                foreach (ParticleSystem ps in r.go.GetComponentsInChildren<ParticleSystem>(true)) ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                Object.Destroy(r.go, 1f);
                n++;
            }
            Running.RemoveAll(r => r.go == null || (r.effect == effect && r.parent == parent));
            if (n > 0 && _logs++ < 40) BriarLog.Info($"FX {effect} stopped ({n})");
        }

        // Moves an effect forward (missile), then stops its emitters and lets the particles fade.
        internal class FxMover : MonoBehaviour
        {
            private float _speed, _left;
            private GameObject _fx;
            public void Init(float speed, float distance, GameObject fx) { _speed = speed; _left = distance; _fx = fx; Object.Destroy(gameObject, distance / Mathf.Max(0.1f, speed) + 2.5f); }
            private void Update()
            {
                if (_left <= 0f) return;
                float step = Mathf.Min(_left, _speed * Time.deltaTime);
                transform.position += transform.forward * step;
                _left -= step;
                if (_left <= 0f && _fx != null)
                    foreach (ParticleSystem ps in _fx.GetComponentsInChildren<ParticleSystem>(true)) ps.Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        // ---------------------------------------------------------------- frenzy look (every machine, local)

        // Called by BriarW.ClientTick when Briar's look switches: the daggers appear when the frenzy starts.
        public static void OnFrenzyLook(Hero hero, EntityAnimation anim, bool frenzied)
        {
            if (frenzied) BriarVfx.Play(DaggersSpawn, hero.position, hero.transform.rotation, hero.transform);
        }

        // Glow on both daggers, at each frenzied attack (BriarVfx.PlayAttack, every machine). LoL lifetime -1 = as long as
        // the emitter (not a permanent effect: first reading was wrong, in-game test 2026-12-13).
        private static readonly Dictionary<Animator, Transform[]> Bones = new Dictionary<Animator, Transform[]>();
        public static void PlayDaggers(Entity caster)
        {
            EntityAnimation anim = caster != null ? caster.Animation : null;
            if (anim == null || anim.animator == null || !BriarAnimations.IsBriarAnimator(anim)) return;
            if (!Bones.TryGetValue(anim.animator, out Transform[] bones) || bones.Any(b => b == null))
            {
                bones = Daggers.Select(d => FindDeep(anim.animator.transform, d.bone)).ToArray();
                Bones[anim.animator] = bones;
                if (bones.Any(b => b == null)) BriarLog.Warn($"FX daggers: bone(s) missing on Briar's model ({string.Join(", ", Daggers.Select(d => d.bone))})");
            }
            for (int i = 0; i < Daggers.Length; i++)
            {
                Transform bone = bones[i];
                if (bone == null) continue;
                GameObject go = BriarVfx.Play(Daggers[i].effect, bone.position, bone.rotation, bone);
                if (go == null) continue;
                // the prefab root carries the sheet scale (1.25): keep it in world space whatever the bone's scale
                Vector3 s = go.transform.localScale, ls = bone.lossyScale;
                go.transform.localScale = new Vector3(s.x / ls.x, s.y / ls.y, s.z / ls.z);
            }
        }

        public static void Clear() { Bones.Clear(); Running.Clear(); }

        private static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform t = FindDeep(root.GetChild(i), name);
                if (t != null) return t;
            }
            return null;
        }
    }
}
