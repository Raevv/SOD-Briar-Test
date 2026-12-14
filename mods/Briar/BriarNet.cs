using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Mirror;
using UnityEngine;

namespace BriarMod
{
    // Co-op: the host sends every client its mod build and its settings (passive, Q, W), so that
    // - both sides check they run the same Briar build (same DLL = same assetIds, same code); a mismatch is shown
    //   in chat (the game itself never checks mod versions);
    // - the client shows the same texts and uses the same Q range as the host, whose values drive the gameplay
    //   (all gameplay is server-side). The client's own settings files are not changed; they come back when it
    //   leaves the host (BriarNet.Tick).
    // Custom NetworkMessage with hand-registered Writer/Reader (mods are not processed by Mirror's Weaver),
    // same pattern as references/Yone/src/YoneBasicAttackVfxReplication.cs.
    public struct BriarSyncMessage : NetworkMessage
    {
        public string build;
        public string passive, q, w, r, e; // JSON of BriarPassiveSettings, BriarQSettings, BriarWSettings, BriarRSettings, BriarESettings
    }

    internal static class BriarNet
    {
        public static string Build { get; private set; } = "?";
        public static bool UsingHostSettings { get; private set; }

        private static BriarModBehaviour _mod;
        private static readonly HashSet<int> _sent = new HashSet<int>();
        private static NetworkConnection _handlerFor;
        private static float _nextCheck;

        static BriarNet()
        {
            Writer<BriarSyncMessage>.write = (wr, m) =>
            {
                wr.WriteString(m.build); wr.WriteString(m.passive); wr.WriteString(m.q); wr.WriteString(m.w); wr.WriteString(m.r); wr.WriteString(m.e);
            };
            Reader<BriarSyncMessage>.read = rd => new BriarSyncMessage
            {
                build = rd.ReadString(), passive = rd.ReadString(), q = rd.ReadString(), w = rd.ReadString(), r = rd.ReadString(), e = rd.ReadString()
            };
        }

        public static void Init(BriarModBehaviour mod)
        {
            _mod = mod;
            try
            {
                string dll = Path.Combine(mod.mod.path, "Briar.dll");
                byte[] hash;
                using (SHA1 sha = SHA1.Create()) hash = sha.ComputeHash(File.ReadAllBytes(dll));
                Build = $"{mod.mod.metadata.modVer}-{BitConverter.ToString(hash, 0, 4).Replace("-", "").ToLowerInvariant()}";
            }
            catch (Exception e) { BriarLog.Warn("Build id: " + e.Message); Build = mod.mod.metadata.modVer; }
            BriarLog.Info("Build " + Build);
        }

        // Host changed its settings: send them again to everyone.
        public static void Resend() => _sent.Clear();

        public static void Tick()
        {
            if (Time.unscaledTime < _nextCheck) return;
            _nextCheck = Time.unscaledTime + 0.5f;

            // Client side: (re)register our handler for each new connection (Mirror clears handlers on shutdown).
            if (NetworkClient.active && NetworkClient.connection != null && _handlerFor != NetworkClient.connection)
            {
                NetworkClient.ReplaceHandler<BriarSyncMessage>(OnMessage, requireAuthentication: false);
                _handlerFor = NetworkClient.connection;
            }
            if (!NetworkClient.active && UsingHostSettings) RestoreLocal();

            // Host side: send to every ready remote client once (again after a settings change).
            if (!NetworkServer.active) { _sent.Clear(); return; }
            foreach (KeyValuePair<int, NetworkConnectionToClient> kv in NetworkServer.connections)
            {
                NetworkConnectionToClient conn = kv.Value;
                if (conn == null || conn is LocalConnectionToClient || !conn.isReady || _sent.Contains(conn.connectionId)) continue;
                try
                {
                    conn.Send(new BriarSyncMessage
                    {
                        build = Build,
                        passive = DewPersistence.ToJson(_mod.passive),
                        q = DewPersistence.ToJson(_mod.headRush),
                        w = DewPersistence.ToJson(_mod.bloodFrenzy),
                        r = DewPersistence.ToJson(_mod.certainDeath),
                        e = DewPersistence.ToJson(_mod.chillingScream)
                    });
                    _sent.Add(conn.connectionId);
                    BriarLog.Info($"Co-op: build and settings sent to client {conn.connectionId}");
                }
                catch (Exception e) { BriarLog.Error("Co-op: send failed", e); _sent.Add(conn.connectionId); }
            }
            _sent.RemoveWhere(id => !NetworkServer.connections.ContainsKey(id));
        }

        private static void OnMessage(BriarSyncMessage m)
        {
            if (NetworkServer.active) return; // the host keeps its own values
            if (m.build != Build)
            {
                string text = $"[Briar] Version du mod différente : hôte {m.build}, toi {Build}. Installez le même Briar.dll, sinon la partie peut se désynchroniser.";
                BriarLog.Warn(text);
                Chat(text);
            }
            else BriarLog.Info($"Co-op: same build as the host ({Build})");
            try
            {
                BriarPassive.Apply((BriarPassiveSettings)DewPersistence.FromJson(m.passive, typeof(BriarPassiveSettings)));
                BriarQTuning.Apply((BriarQSettings)DewPersistence.FromJson(m.q, typeof(BriarQSettings)));
                BriarW.Apply((BriarWSettings)DewPersistence.FromJson(m.w, typeof(BriarWSettings)));
                BriarR.Apply((BriarRSettings)DewPersistence.FromJson(m.r, typeof(BriarRSettings)));
                BriarE.Apply((BriarESettings)DewPersistence.FromJson(m.e, typeof(BriarESettings)));
                UsingHostSettings = true;
                BriarLog.Info("Co-op: using the host's settings (yours are kept on disk)");
            }
            catch (Exception e) { BriarLog.Error("Co-op: host settings not applied", e); }
        }

        // Back to this machine's own settings (left the host, or settings edited while not connected).
        public static void RestoreLocal()
        {
            UsingHostSettings = false;
            if (_mod == null) return;
            BriarPassive.Apply(_mod.passive);
            BriarQTuning.Apply(_mod.headRush);
            BriarW.Apply(_mod.bloodFrenzy);
            BriarR.Apply(_mod.certainDeath);
            BriarE.Apply(_mod.chillingScream);
            BriarLog.Info("Co-op: back to your own settings");
        }

        private static void Chat(string text)
        {
            try
            {
                ChatManager chat = NetworkedManagerBase<ChatManager>.softInstance;
                if (chat != null) chat.ShowMessageLocally(new ChatManager.Message { type = ChatManager.MessageType.Raw, content = text });
            }
            catch (Exception e) { BriarLog.Warn("Chat: " + e.Message); }
        }

        public static void Shutdown()
        {
            try { if (NetworkClient.active) NetworkClient.UnregisterHandler<BriarSyncMessage>(); } catch { }
            _handlerFor = null;
            _sent.Clear();
            _mod = null;
        }
    }
}
