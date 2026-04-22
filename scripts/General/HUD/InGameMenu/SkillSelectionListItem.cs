

using System;
using Godot;

public partial class SkillSelectionListItem : PanelContainer
{
	[Export] private Label NameLabel;
	[Export] private TextureRect Icon;
	[Export] private Label DescriptionLabel;
	public event Action<SkillsData> Clicked;
	private SkillsData skillsData;
	[Export] private StyleBoxFlat HoveredStyle;
	[Export] private StyleBoxFlat NormalStyle;
	private Tween HoverTween;

	public void Setup(SkillsData Skill)
	{

		NameLabel.Text = Skill.Name;
		Icon.Texture = Skill.Icon;
		DescriptionLabel.Text = Skill.Description;
		skillsData = Skill;
		MouseFilter = Control.MouseFilterEnum.Stop;
		GuiInput += OnClickableGuiInput;
		MouseEntered += OnMouseEntered;
		MouseExited += OnMouseExited;
		OnMouseExited();
	}
	private void AnimateScale(Vector2 target)
	{
		HoverTween?.Kill();

		HoverTween = CreateTween();
		HoverTween.TweenProperty(this, "scale", target, 0.1f)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.Out);
	}

	private void OnMouseEntered()
	{
		ApplyStyle(HoveredStyle);
		AnimateScale(new Vector2(1.02f, 1.02f));
	}

	private void OnMouseExited()
	{
		ApplyStyle(NormalStyle);
		AnimateScale(new Vector2(1.0f, 1.0f));

	}

	private void ApplyStyle(StyleBoxFlat style)
	{
		if (style == null) return;

		var runtimeStyle = style.Duplicate() as StyleBoxFlat;
		AddThemeStyleboxOverride("panel", runtimeStyle);
	}
	private void OnClickableGuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton mb &&
			mb.Pressed &&
			mb.ButtonIndex == MouseButton.Left)
		{

			Clicked?.Invoke(skillsData);
		}
	}
}
