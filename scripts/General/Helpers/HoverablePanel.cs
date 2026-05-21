using Godot;
using System;

public partial class HoverablePanel : PanelContainer
{

    [Export] protected bool NeedLabel = false;
    [Export] protected float ScaleAmount = 1.03f;
    [Export] protected float Duration = 0.12f;
    [Export] public Label Label;
    [Export]
    TextureRect Icon;
    public event Action<HoverablePanel> Clicked;
    protected StyleBoxFlat runtimeStyle;
    protected Tween tween;
    private bool isPrimarySelected = false;
    private bool isSecondarySelected = false;
    [ExportGroup("Equipment Styles")]
    [Export] protected StyleBoxFlat PrimarySelectedStyle, NormalStyle, SecondarySelectedStyle, HoveredStyle;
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

    // NEW
    public void SetSelected(
        bool primarySelected,
        bool secondarySelected)
    {
        isPrimarySelected = primarySelected;
        isSecondarySelected = secondarySelected;
        UpdateSelectionVisual();
    }

    private void UpdateSelectionVisual()
    {
        if (isPrimarySelected && PrimarySelectedStyle != null)
        {
            AnimateTo(
                PrimarySelectedStyle,
                new Vector2(ScaleAmount, ScaleAmount)
            );

            return;
        }

        if (isSecondarySelected && SecondarySelectedStyle != null)
        {
            AnimateTo(
                SecondarySelectedStyle,
                new Vector2(ScaleAmount, ScaleAmount)
            );

            return;
        }
        
        if (isSecondarySelected && SecondarySelectedStyle != null)
        {
            AnimateTo(
                HoveredStyle,
                new Vector2(ScaleAmount, ScaleAmount)
            );

            return;
        }

        AnimateTo(NormalStyle, Vector2.One);
    }

    private void SetupStyle()
    {
        runtimeStyle = new StyleBoxFlat();

        if (NormalStyle != null)
        {
            runtimeStyle.BgColor = NormalStyle.BgColor;
            runtimeStyle.BorderColor = NormalStyle.BorderColor;

            runtimeStyle.SetBorderWidthAll(
                NormalStyle.BorderWidthLeft
            );
        }

        AddThemeStyleboxOverride("panel", runtimeStyle);
    }

    protected virtual void OnHoverEnter()
    {
        // keep equipment style priority
        if (isPrimarySelected || isSecondarySelected)
            return;

        AnimateTo(
            HoveredStyle,
            new Vector2(ScaleAmount, ScaleAmount)
        );
    }

    protected virtual void OnHoverExit()
    {
        // restore equipment style if selected
        if (isPrimarySelected || isSecondarySelected)
        {
            UpdateSelectionVisual();
            return;
        }

        AnimateTo(NormalStyle, Vector2.One);
    }

    private void AnimateTo(
        StyleBoxFlat target,
        Vector2 scaleTarget)
    {
        if (target == null || runtimeStyle == null)
            return;

        if (tween != null && tween.IsValid())
            tween.Kill();

        tween = CreateTween();

        tween.SetEase(Tween.EaseType.Out);
        tween.SetTrans(Tween.TransitionType.Cubic);

        float d = Duration;

        tween.Parallel().TweenProperty(
            runtimeStyle,
            "bg_color",
            target.BgColor,
            d
        );

        tween.Parallel().TweenProperty(
            runtimeStyle,
            "border_color",
            target.BorderColor,
            d
        );

        tween.Parallel().TweenProperty(
            runtimeStyle,
            "corner_radius_top_left",
            target.CornerRadiusTopLeft,
            d
        );

        tween.Parallel().TweenProperty(
            runtimeStyle,
            "corner_radius_top_right",
            target.CornerRadiusTopRight,
            d
        );

        tween.Parallel().TweenProperty(
            runtimeStyle,
            "corner_radius_bottom_left",
            target.CornerRadiusBottomLeft,
            d
        );

        tween.Parallel().TweenProperty(
            runtimeStyle,
            "corner_radius_bottom_right",
            target.CornerRadiusBottomRight,
            d
        );

        tween.Parallel().TweenProperty(
            this,
            "scale",
            scaleTarget,
            d
        );
    }

    private void OnGuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb &&
            mb.Pressed &&
            mb.ButtonIndex == MouseButton.Left)
        {
            AnimateClick();

            Clicked?.Invoke(this);
        }
    }

    private void AnimateClick()
    {
        if (tween != null && tween.IsValid())
            tween.Kill();

        tween = CreateTween();

        tween.SetEase(Tween.EaseType.Out);

        tween.TweenProperty(
            this,
            "scale",
            new Vector2(0.97f, 0.97f),
            0.05f
        );

        Vector2 target =
            GetGlobalMousePosition().DistanceTo(
                GetGlobalRect().GetCenter()
            ) < 200
            ? new Vector2(ScaleAmount, ScaleAmount)
            : Vector2.One;

        tween.TweenProperty(
            this,
            "scale",
            target,
            0.08f
        );
    }
}