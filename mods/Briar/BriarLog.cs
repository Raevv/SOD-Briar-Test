using System;
using UnityEngine;

namespace BriarMod
{
    // All logs are prefixed with [Briar] so tools/log.ps1 picks them up.
    internal static class BriarLog
    {
        public static void Info(string msg) => Debug.Log("[Briar] " + msg);
        public static void Warn(string msg) => Debug.LogWarning("[Briar] " + msg);
        public static void Error(string msg) => Debug.LogError("[Briar] " + msg);
        public static void Error(string msg, Exception e) => Debug.LogError("[Briar] " + msg + "\n" + e);
    }
}
