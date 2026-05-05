using Godot;
using System;

public partial class HoverablePanel : PanelContainer
{
    [Export] protected StyleBoxFlat NormalStyle;
    [Export] protected StyleBoxFlat HoveredStyle;
    [Export] protected bool NeedLabel = false; 
    [Export] protected float ScaleAmount = 1.03f;
    [Export] protected float Duration = 0.12f;
    [Export] public Label Label;
    public event Action<HoverablePanel> Clicked;

    protected StyleBoxFlat runtimeStyle;
    protected Tween tween;
    [Export]
    TextureRect Icon;
    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Stop;
        SetupStyle();
        MouseEntered += OnHoverEnter;
        MouseExited += OnHoverExit;
        GuiInput += OnGuiInput;
        OnHoverExit();
        Label.Visible = NeedLabel;
    }

    public void SetUpIcon(Texture2D icon)
    {
        Icon.Texture = icon;
    }

    private void SetupStyle()
    {
        runtimeStyle = new StyleBoxFlat();

        if (NormalStyle != null)
        {
            runtimeStyle.BgColor = NormalStyle.BgColor;
            runtimeStyle.BorderColor = NormalStyle.BorderColor;
            runtimeStyle.SetBorderWidthAll(NormalStyle.BorderWidthLeft);
        }

        AddThemeStyleboxOverride("panel", runtimeStyle);
    }

    protected virtual void OnHoverEnter()
    {
        AnimateTo(HoveredStyle, new Vector2(ScaleAmount, ScaleAmount));
    }

    protected virtual void OnHoverExit()
    {
        AnimateTo(NormalStyle, Vector2.One);
    }

    private void AnimateTo(StyleBoxFlat target, Vector2 scaleTarget)
    {
        if (target == null || runtimeStyle == null) return;

        if (tween != null && tween.IsValid())
            tween.Kill();

        tween = CreateTween();
        tween.SetEase(Tween.EaseType.Out);
        tween.SetTrans(Tween.TransitionType.Cubic);

        float d = Duration;

        tween.Parallel().TweenProperty(runtimeStyle, "bg_color", target.BgColor, d);
        tween.Parallel().TweenProperty(runtimeStyle, "border_color", target.BorderColor, d);
        tween.Parallel().TweenProperty(runtimeStyle, "corner_radius_top_left", target.CornerRadiusTopLeft, d);
        tween.Parallel().TweenProperty(runtimeStyle, "corner_radius_top_right", target.CornerRadiusTopRight, d);
        tween.Parallel().TweenProperty(runtimeStyle, "corner_radius_bottom_left", target.CornerRadiusBottomLeft, d);
        tween.Parallel().TweenProperty(runtimeStyle, "corner_radius_bottom_right", target.CornerRadiusBottomRight, d);
        tween.Parallel().TweenProperty(this, "scale", scaleTarget, d);
    }

    private void OnGuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb &&
            mb.Pressed &&
            mb.ButtonIndex == MouseButton.Left)
        {
            AnimateClick();
            Clicked?.Invoke(this); // 🔥 notify parent
        }
    }

    private void AnimateClick()
    {
        if (tween != null && tween.IsValid())
            tween.Kill();

        tween = CreateTween();
        tween.SetEase(Tween.EaseType.Out);
        tween.TweenProperty(this, "scale", new Vector2(0.97f, 0.97f), 0.05f);
        Vector2 target = GetGlobalMousePosition().DistanceTo(GetGlobalRect().GetCenter()) < 200
            ? new Vector2(ScaleAmount, ScaleAmount)
            : Vector2.One;

        tween.TweenProperty(this, "scale", target, 0.08f);
    }
}