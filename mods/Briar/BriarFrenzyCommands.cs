// Console command briar_frenzy: live state of Briar's two frenzy states (Blood Frenzy W, Hematomania R).
// Toggles an on-screen line (top left) and, while a state is active, one [Briar] Frenzy line per second in the log.
using UnityEngine;

namespace BriarMod
{
    public partial class BriarModBehaviour
    {
        private static bool _frenzyHud;
        private static string _frenzyText = "";
        private static float _frenzyNextText, _frenzyNextLog;
        private static GUIStyle _frenzyStyle;

        [ConsoleCommand("Briar: live frenzy states on screen + 1 log line/s: Blood Frenzy W (on, time left, Snack Attack available/used) and Hematomania R (on, time left)", "briar_frenzy")]
        private void FrenzyCommand()
        {
            _frenzyHud = !_frenzyHud;
            BriarLog.Info($"Frenzy live view {(_frenzyHud ? "ON" : "OFF")}: " + BriarW.FrenzyStatus(LocalHero()));
        }

        private static Hero LocalHero() => DewPlayer.local != null ? DewPlayer.local.hero : null;

        // Called by Update.
        private static void FrenzyHudTick()
        {
            if (!_frenzyHud || Time.unscaledTime < _frenzyNextText) return;
            _frenzyNextText = Time.unscaledTime + 0.1f;
            Hero hero = LocalHero();
            _frenzyText = BriarW.FrenzyStatus(hero);
            if (hero != null && BriarW.IsFrenzied(hero) && Time.unscaledTime >= _frenzyNextLog)
            {
                _frenzyNextLog = Time.unscaledTime + 1f;
                BriarLog.Info("Frenzy: " + _frenzyText);
            }
        }

        private void OnGUI()
        {
            if (!_frenzyHud || string.IsNullOrEmpty(_frenzyText)) return;
            if (_frenzyStyle == null)
                _frenzyStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true, normal = { textColor = new Color(1f, 0.85f, 0.4f) } };
            string text = _frenzyText.Replace(" | ", "\n");
            GUI.Box(new Rect(10, 10, 620, 110), GUIContent.none);
            GUI.Label(new Rect(18, 14, 604, 104), text, _frenzyStyle);
        }
    }
}
