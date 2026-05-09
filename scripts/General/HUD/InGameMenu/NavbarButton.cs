using Godot;
using System;

public partial class NavbarButton : PanelContainer
{
	[Signal]
	public delegate void ButtonPressedEventHandler();

	[ExportGroup("Colors (Label)")]
	[Export] private Color SelectedColorLabel;
	[Export] private Color BaseColorLabel;

	[ExportGroup("Animation")]
	[Export] private float HoverScale = 1.08f;
	[Export] private float AnimationDuration = 0.12f;

	[ExportGroup("Data")]
	[Export] private Label label;
	[Export] private Texture2D icon;
	[Export] private string Text;
	[Export] private TextureRect IconTexture;
	[Export] public NavigationTab Tab;

	[ExportGroup("Panel Styles")]
	[Export] private StyleBoxFlat BasePanelStyle;
	[Export] private StyleBoxFlat HoverPanelStyle;
	[Export] private StyleBoxFlat SelectedPanelStyle;
	private Tween tween;

	private bool isHovered = false;
	private bool isSelected = false;

	public override void _Ready()
	{
		MouseFilter = MouseFilterEnum.Stop;

		MouseEntered += OnHoverEnter;
		MouseExited += OnHoverExit;

		SetupUI();
		ApplyBaseState();
	}

	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent)
		{
			if (mouseEvent.ButtonIndex == MouseButton.Left && mouseEvent.Pressed)
			{
				EmitSignal(SignalName.ButtonPressed);
			}
		}
	}

	private void SetupUI()
	{
		if (IconTexture != null)
			IconTexture.Texture = icon;

		if (label != null)
			label.Text = Text;

		ApplyPanelStyle(BasePanelStyle);
	}

	private void ApplyBaseState()
	{
		if (label != null)
			label.Modulate = BaseColorLabel;

		ApplyPanelStyle(BasePanelStyle);
	}

	private void OnHoverEnter()
	{
		isHovered = true;

		if (!isSelected)
			AnimateHover(true);
	}

	private void OnHoverExit()
	{
		isHovered = false;

		if (!isSelected)
			AnimateHover(false);
	}

	private void AnimateHover(bool active)
	{
		if (isSelected)
			return;

		Vector2 targetScale = active ? Vector2.One * HoverScale : Vector2.One;
		Color targetColor = active ? SelectedColorLabel : BaseColorLabel;

		bool shouldAnimate = false;

		// Determine if we actually need animation
		if (Mathf.Abs((Scale - targetScale).X) > 0.001f)
			shouldAnimate = true;

		if (label != null && label.Modulate != targetColor)
			shouldAnimate = true;

		// Style is instant (NOT tweened)
		ApplyPanelStyle(active ? HoverPanelStyle : BasePanelStyle);

		// If nothing changes → DO NOT create tween (fixes crash)
		if (!shouldAnimate)
			return;

		tween?.Kill();
		tween = CreateTween();
		tween.SetEase(Tween.EaseType.Out);
		tween.SetTrans(Tween.TransitionType.Cubic);

		// SCALE
		tween.TweenProperty(this, "scale", targetScale, AnimationDuration);

		// LABEL
		if (label != null)
		{
			tween.Parallel().TweenProperty(label, "modulate", targetColor, AnimationDuration);
		}
	}
	public void SetSelected(bool selected)
	{
		isSelected = selected;

		tween?.Kill();

		Vector2 targetScale = Vector2.One;
		Color targetColor = selected ? SelectedColorLabel : BaseColorLabel;

		ApplyPanelStyle(selected ? SelectedPanelStyle :
						(isHovered ? HoverPanelStyle : BasePanelStyle));

		// If nothing changes → no tween needed
		if (Scale == targetScale && label?.Modulate == targetColor)
			return;

		tween = CreateTween();
		tween.SetEase(Tween.EaseType.Out);
		tween.SetTrans(Tween.TransitionType.Cubic);

		tween.TweenProperty(this, "scale", targetScale, AnimationDuration);

		if (label != null)
			tween.Parallel().TweenProperty(label, "modulate", targetColor, AnimationDuration);
	}

	private void ApplyPanelStyle(StyleBoxFlat style)
	{
		if (style == null)
			return;

		AddThemeStyleboxOverride("panel", style);
	}
}