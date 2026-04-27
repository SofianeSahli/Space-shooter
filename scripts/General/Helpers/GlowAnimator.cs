using Godot;

public partial class GlowAnimator : Node2D
{
    public enum GlowMode
    {
        SmoothPulse,
        Blink,
        Flicker
    }

    [Export] public CanvasItem Target;
    [Export] public GlowMode Mode = GlowMode.Blink;

    [Export] public float Speed = 4f;
    [Export] public float MinStrength = 0f;
    [Export] public float MaxStrength = 2f;

    [Export] public float Threshold = 0.5f; // for blink

    private float time;

    public override void _Process(double delta)
    {
        if (Target == null) return;

        time += (float)delta;

        var mat = Target.Material as ShaderMaterial;
        if (mat == null) return;

        float value = 0f;

        switch (Mode)
        {
            case GlowMode.SmoothPulse:
                value = Mathf.Lerp(
                    MinStrength,
                    MaxStrength,
                    (Mathf.Sin(time * Speed) + 1f) / 2f
                );
                break;

            case GlowMode.Blink:
                float pulse = Mathf.Sin(time * Speed) * 0.5f + 0.5f;
                value = pulse > Threshold ? MaxStrength : MinStrength;
                break;

            case GlowMode.Flicker:
                float noise = Mathf.Abs(Mathf.Sin(time * Speed * 3.7f) * 1000f);
                float rand = noise - Mathf.Floor(noise);
                value = rand > Threshold ? MaxStrength : MinStrength;
                break;
        }

        mat.SetShaderParameter("glow_strength", value);
    }
}