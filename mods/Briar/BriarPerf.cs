using System.Diagnostics;
using UnityEngine;

namespace BriarMod
{
    // Lightweight profiler for the mod's per-frame costs (debug of a FPS drop in the lobby).
    // Each hot spot calls Begin()/End(slot); every 5 s one "[Briar] Perf" line: FPS, then calls and ms per frame.
    // Toggle with the console command briar_perf (on by default while we look for the drop).
    internal static class BriarPerf
    {
        public static bool Enabled = true;
        public const int Update = 0, LocData = 1, UiValue = 2, TryUiValue = 3, SkillIncluded = 4, SkinIncluded = 5, HeroIncluded = 6,
                         ResolveClip = 7, LoadRaw = 8, Count = 9;
        private static readonly string[] Names = { "Update", "Loc.data", "GetUIValue", "TryGetUIValue", "IsSkillIncluded", "IsSkinIncluded", "IsHeroIncluded", "ResolveClip", "LoadRaw" };
        private static readonly long[] Ticks = new long[Count];
        private static readonly long[] Calls = new long[Count];
        private static int _frames;
        private static float _since = -1f;

        public static long Begin() => Enabled ? Stopwatch.GetTimestamp() : 0L;

        public static void End(int slot, long start)
        {
            if (!Enabled || start == 0L) return;
            Ticks[slot] += Stopwatch.GetTimestamp() - start;
            Calls[slot]++;
        }

        public static void Frame()
        {
            if (!Enabled) return;
            _frames++;
            float now = Time.realtimeSinceStartup;
            if (_since < 0f) { _since = now; return; }
            if (now - _since < 5f) return;
            var sb = new System.Text.StringBuilder();
            sb.Append($"Perf: {_frames / (now - _since):0.0} FPS");
            for (int i = 0; i < Count; i++)
            {
                if (Calls[i] == 0) continue;
                double ms = Ticks[i] * 1000.0 / Stopwatch.Frequency / _frames;
                sb.Append($" | {Names[i]} {Calls[i] / (double)_frames:0.#}/frame {ms:0.000} ms/frame");
                Ticks[i] = 0; Calls[i] = 0;
            }
            BriarLog.Info(sb.ToString());
            _frames = 0;
            _since = now;
        }
    }
}
