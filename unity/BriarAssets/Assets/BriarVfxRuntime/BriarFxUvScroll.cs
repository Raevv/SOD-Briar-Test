// Scrolls the texture of a single-particle mesh emitter like LoL's birthUVOffset + particleUVScrollRate.
// URP Particles/Unlit (and the game's copy, Dew/Dew Particles Unlit) ignore _BaseMap_ST, so the scroll is
// applied to the UVs of a per-instance copy of the particle mesh: it works with any shader.
// Preview only: in the game the mod adds its own equivalent (a bundle cannot reference this script, docs/VFX_GUIDE.md §3).
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class BriarFxUvScroll : MonoBehaviour
{
    public Vector2 uvOffset;                 // offset at birth
    public Vector2 uvScale = Vector2.one;    // tiling
    public bool flipV;
    public float lifetime = 1f;              // particle life, to normalize the curves
    public AnimationCurve scrollU = AnimationCurve.Constant(0, 1, 0); // UV per second, over normalized life
    public AnimationCurve scrollV = AnimationCurve.Constant(0, 1, 0);

    private ParticleSystem _ps;
    private ParticleSystemRenderer _renderer;
    private Mesh _source, _copy;
    private Vector2[] _baseUv, _uv;

    private void Awake()
    {
        _ps = GetComponent<ParticleSystem>();
        _renderer = GetComponent<ParticleSystemRenderer>();
    }

    private void LateUpdate()
    {
        if (_ps != null) Apply(_ps.time); // single burst at t=0: particle age = emitter time
    }

    private void OnDestroy()
    {
        if (_copy == null) return;
        if (_renderer != null && _source != null) _renderer.mesh = _source;
        if (Application.isPlaying) Destroy(_copy); else DestroyImmediate(_copy);
    }

    // UVs after 'age' seconds = base UV * scale + (start offset + integral of the scroll rate).
    public void Apply(float age)
    {
        if (_renderer == null) Awake();
        if (_copy == null)
        {
            _source = _renderer.mesh;
            if (_source == null) return;
            _copy = Instantiate(_source);
            _copy.name = _source.name + " (uv scroll)";
            _copy.hideFlags = HideFlags.DontSave;
            _baseUv = _source.uv;
            _uv = new Vector2[_baseUv.Length];
            _renderer.mesh = _copy;
        }
        Vector2 off = uvOffset;
        const int steps = 32;
        float dt = age / steps;
        for (int i = 0; i < steps; i++)
        {
            float t = Mathf.Clamp01((i + 0.5f) * dt / Mathf.Max(lifetime, 1e-4f));
            off.x += scrollU.Evaluate(t) * dt;
            off.y += scrollV.Evaluate(t) * dt;
        }
        float sy = flipV ? -uvScale.y : uvScale.y;
        // computed in LoL's UV space (v down) then converted back (the .scb loader stores v' = 1 - v)
        for (int i = 0; i < _uv.Length; i++)
            _uv[i] = new Vector2(_baseUv[i].x * uvScale.x + off.x, 1f - ((1f - _baseUv[i].y) * sy + off.y));
        _copy.uv = _uv;
    }
}
