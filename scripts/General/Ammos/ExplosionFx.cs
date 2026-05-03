using Godot;
public partial class ExplosionFx : Node2D
{
    [Export] public float Duration = 0.4f;

    private GpuParticles2D particles;
    private ShaderMaterial mat;

    public override void _Ready()
    {
        particles = GetNodeOrNull<GpuParticles2D>("Particles");

        if (particles != null)
            particles.Emitting = true;

        if (particles != null)
        {
            mat = particles.Material as ShaderMaterial;

            if (mat != null)
            {
                mat = (ShaderMaterial)mat.Duplicate();
                particles.Material = mat;

                mat.SetShaderParameter("enabled", 1f);
                mat.SetShaderParameter("progress", 0f);
            }
        }

        Play();
    }

    private void Play()
    {
        var tween = CreateTween();
        tween.SetParallel(true);

        if (mat != null)
        {
            tween.TweenMethod(
                Callable.From<float>(v => mat.SetShaderParameter("progress", v)),
                0f,
                1f,
                Duration
            );

            tween.TweenMethod(
        Callable.From<float>(v => mat.SetShaderParameter("enabled", v)),
        0f, 1f, 0.08f
    );

            tween.TweenMethod(
                Callable.From<float>(v => mat.SetShaderParameter("progress", v)),
                0f, 1f, 0.35f
            ).SetTrans(Tween.TransitionType.Cubic)
             .SetEase(Tween.EaseType.Out);




        }

        tween.TweenProperty(particles, "scale", Vector2.One * 3f, Duration);

        tween.Finished += QueueFree;
    }
}