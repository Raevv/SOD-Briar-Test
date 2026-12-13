// Scrolls the texture of a single-particle emitter like LoL's birthUVOffset + particleUVScrollRate
// (URP Particles/Unlit has no UV scrolling). Preview only: in the game, the mod adds its own equivalent
// (a bundle cannot reference this script, see docs/VFX_GUIDE.md §3).
using UnityEngine;

[ExecuteAlways]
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
    private MaterialPropertyBlock _block;
    private static readonly int BaseMapST = Shader.PropertyToID("_BaseMap_ST");

    private void OnEnable()
    {
        _ps = GetComponent<ParticleSystem>();
        _renderer = GetComponent<ParticleSystemRenderer>();
        _block ??= new MaterialPropertyBlock();
        Apply(0f);
    }

    private void LateUpdate()
    {
        if (_ps != null) Apply(_ps.time); // single burst at t=0: particle age = emitter time
    }

    // Offset after 'age' seconds = start offset + integral of the scroll rate.
    public void Apply(float age)
    {
        if (_renderer == null) return;
        Vector2 off = uvOffset;
        const int steps = 32;
        float dt = age / steps;
        for (int i = 0; i < steps; i++)
        {
            float t = Mathf.Clamp01((i + 0.5f) * dt / Mathf.Max(lifetime, 1e-4f));
            off.x += scrollU.Evaluate(t) * dt;
            off.y += scrollV.Evaluate(t) * dt;
        }
        _renderer.GetPropertyBlock(_block);
        _block.SetVector(BaseMapST, new Vector4(uvScale.x, flipV ? -uvScale.y : uvScale.y, off.x, off.y));
        _renderer.SetPropertyBlock(_block);
    }
}
