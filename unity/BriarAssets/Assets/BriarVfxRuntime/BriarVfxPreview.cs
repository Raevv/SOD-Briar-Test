// Preview helper for Assets/Briar/VFX/VFX_Preview.unity: replays every effect every 2 seconds.
// Keys (Game view must have focus): Espace = ralenti x0.25 on/off, R = rejouer maintenant, P = pause.
using UnityEngine;

public class BriarVfxPreview : MonoBehaviour
{
    public GameObject[] effects;
    public float interval = 2f;
    public float slowScale = 0.25f;

    private float _timer;
    private bool _slow, _paused;

    private void Start() => ReplayAll();

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) { _slow = !_slow; ApplyTimeScale(); }
        if (Input.GetKeyDown(KeyCode.P)) { _paused = !_paused; ApplyTimeScale(); }
        if (Input.GetKeyDown(KeyCode.R)) ReplayAll();
        _timer += Time.deltaTime;
        if (_timer >= interval) ReplayAll();
    }

    private void ApplyTimeScale() => Time.timeScale = _paused ? 0f : _slow ? slowScale : 1f;

    private void OnDisable() => Time.timeScale = 1f;

    public void ReplayAll()
    {
        _timer = 0f;
        foreach (GameObject fx in effects)
        {
            if (fx == null) continue;
            foreach (ParticleSystem ps in fx.GetComponentsInChildren<ParticleSystem>(true))
            {
                ps.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
                ps.Play(false);
            }
        }
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 600, 22), $"Espace : ralenti x{slowScale} ({(_slow ? "ON" : "off")})   R : rejouer   P : pause ({(_paused ? "ON" : "off")})");
    }
}
