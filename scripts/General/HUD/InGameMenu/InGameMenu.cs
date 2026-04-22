using Godot;
using System;
using System.Collections.Generic;

public partial class InGameMenu : CanvasLayer
{
	[Export] private PanelContainer[] MenuActions;
	[Export] private PanelContainer[] MenuContents;

	[Export] private StyleBoxFlat HoveredStyle;
	[Export] private StyleBoxFlat NormalStyle;

	private readonly Dictionary<PanelContainer, StyleBoxFlat> runtimeStyles = new();
	private readonly Dictionary<PanelContainer, Tween> activeTweens = new();
	private readonly Dictionary<PanelContainer, PanelState> states = new();

	private PanelContainer SelectedPanel;
	private int currentIndex = -1;

	private enum PanelState
	{
		Normal,
		Hovered,
		Selected
	}

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		Visible = false;
		SetupMenuActions();
		SetupMenuContents();
	}

	public override void _Input(InputEvent @event)
	{
		if (Input.IsActionJustPressed("Map"))
		{
			OpenTab(0);
		}
	}

	private void SetupMenuActions()
	{
		for (int i = 0; i < MenuActions.Length; i++)
		{
			var panel = MenuActions[i];
			if (panel == null) continue;

			var p = panel;

			// Create a NEW StyleBoxFlat for each panel (don't duplicate)
			var runtimeStyle = new StyleBoxFlat();

			// Copy properties from NormalStyle
			if (NormalStyle != null)
			{
				runtimeStyle.BgColor = NormalStyle.BgColor;
				runtimeStyle.BorderColor = NormalStyle.BorderColor;
				runtimeStyle.BorderWidthLeft = NormalStyle.BorderWidthLeft;
				runtimeStyle.BorderWidthTop = NormalStyle.BorderWidthTop;
				runtimeStyle.BorderWidthRight = NormalStyle.BorderWidthRight;
				runtimeStyle.BorderWidthBottom = NormalStyle.BorderWidthBottom;
				runtimeStyle.CornerRadiusTopLeft = NormalStyle.CornerRadiusTopLeft;
				runtimeStyle.CornerRadiusTopRight = NormalStyle.CornerRadiusTopRight;
				runtimeStyle.CornerRadiusBottomLeft = NormalStyle.CornerRadiusBottomLeft;
				runtimeStyle.CornerRadiusBottomRight = NormalStyle.CornerRadiusBottomRight;
				runtimeStyle.ShadowSize = NormalStyle.ShadowSize;
				runtimeStyle.ShadowOffset = NormalStyle.ShadowOffset;
				runtimeStyle.ShadowColor = NormalStyle.ShadowColor;
			}

			runtimeStyles[p] = runtimeStyle;
			p.AddThemeStyleboxOverride("panel", runtimeStyle);
			states[p] = PanelState.Normal;

			p.MouseFilter = Control.MouseFilterEnum.Stop;

			int index = i;

			p.MouseEntered += () =>
			{
				if (states[p] != PanelState.Selected)
					SetState(p, PanelState.Hovered);
			};

			p.MouseExited += () =>
			{
				if (states[p] != PanelState.Selected)
					SetState(p, PanelState.Normal);
			};

			p.GuiInput += (InputEvent e) =>
			{
				if (e is InputEventMouseButton mb && mb.Pressed && mb.ButtonIndex == MouseButton.Left)
				{
					SelectPanel(p, index);
				}
			};
		}
	}

	private void SetupMenuContents()
	{
		foreach (var content in MenuContents)
		{
			if (content == null) continue;

			content.Visible = false;
			content.Modulate = new Color(1, 1, 1, 0);
			content.Scale = new Vector2(1f, 0f);
		}
	}

	private void SetState(PanelContainer panel, PanelState state)
	{
		if (activeTweens.TryGetValue(panel, out var oldTween))
			oldTween.Kill();

		states[panel] = state;

		var style = runtimeStyles[panel];

		var tween = panel.CreateTween();
		tween.SetTrans(Tween.TransitionType.Quad);
		tween.SetEase(Tween.EaseType.Out);

		activeTweens[panel] = tween;

		switch (state)
		{
			case PanelState.Normal:
				if (NormalStyle != null)
					AnimateStyle(style, NormalStyle, tween);
				tween.Parallel().TweenProperty(panel, "scale", Vector2.One, 0.12f);

				break;

			case PanelState.Hovered:
				if (HoveredStyle != null)
					AnimateStyle(style, HoveredStyle, tween);
				tween.Parallel().TweenProperty(panel, "scale", new Vector2(1.03f, 1.03f), 0.12f);
				break;

			case PanelState.Selected:
				if (HoveredStyle != null)
					AnimateStyle(style, HoveredStyle, tween);
				tween.Parallel().TweenProperty(panel, "scale", new Vector2(1.5f, 1.5f), 0.12f);
				break;
		}
	}

	private void SelectPanel(PanelContainer panel, int index)
	{
		if (SelectedPanel == panel && currentIndex == index)
			return;

		// Reset previous selected panel
		if (SelectedPanel != null && runtimeStyles.ContainsKey(SelectedPanel))
		{
			SetState(SelectedPanel, PanelState.Normal);
		}

		SelectedPanel = panel;
		currentIndex = index;
		SetState(panel, PanelState.Selected);
		ShowContent(index);
	}
	private void ShowContent(int index)
	{
		for (int i = 0; i < MenuContents.Length; i++)
		{
			var content = MenuContents[i];
			if (content == null) continue;
			if (i == index)
			{
				content.PivotOffset = new Vector2(content.Size.X / 2, 0);
				content.Scale = new Vector2(1, 0);

				if (content.HasMeta("tween"))
				{
					var existingTween = content.GetMeta("tween").As<Tween>();
					if (existingTween != null && existingTween.IsValid())
						existingTween.Kill();
					content.RemoveMeta("tween");
				}
				content.Visible = true;
				content.Modulate = new Color(1, 1, 1, 1);
				var tween = content.CreateTween();
				tween.SetTrans(Tween.TransitionType.Cubic);
				tween.SetEase(Tween.EaseType.Out);
				content.SetMeta("tween", tween);
				tween.TweenProperty(content, "scale:y", 1f, 0.35f);
				tween.Finished += () =>
				{
					if (content.HasMeta("tween"))
						content.RemoveMeta("tween");
				};
			}
			else if (content.Visible)
			{
				content.Visible = false;
				content.CustomMinimumSize = Vector2.Zero;

				if (content.HasMeta("tween"))
				{
					var existingTween = content.GetMeta("tween").As<Tween>();
					if (existingTween != null && existingTween.IsValid())
						existingTween.Kill();
					content.RemoveMeta("tween");
				}
			}
		}
	}
	private void AnimateStyle(StyleBoxFlat from, StyleBoxFlat to, Tween tween)
	{
		float duration = 0.1f;

		// Only tween properties that exist
		tween.Parallel().TweenProperty(from, "bg_color", to.BgColor, duration);
		tween.Parallel().TweenProperty(from, "border_color", to.BorderColor, duration);
		tween.Parallel().TweenProperty(from, "border_width_left", (float)to.BorderWidthLeft, duration);
		tween.Parallel().TweenProperty(from, "border_width_top", (float)to.BorderWidthTop, duration);
		tween.Parallel().TweenProperty(from, "border_width_right", (float)to.BorderWidthRight, duration);
		tween.Parallel().TweenProperty(from, "border_width_bottom", (float)to.BorderWidthBottom, duration);
		tween.Parallel().TweenProperty(from, "corner_radius_top_left", (float)to.CornerRadiusTopLeft, duration);
		tween.Parallel().TweenProperty(from, "corner_radius_top_right", (float)to.CornerRadiusTopRight, duration);
		tween.Parallel().TweenProperty(from, "corner_radius_bottom_left", (float)to.CornerRadiusBottomLeft, duration);
		tween.Parallel().TweenProperty(from, "corner_radius_bottom_right", (float)to.CornerRadiusBottomRight, duration);

	}

	public void ToggleMenu()
	{
		Visible = !Visible;
		GetTree().Paused = Visible;
	}

	public void OpenTab(int index)
	{

		if (index >= 0 && index < MenuActions.Length)
		{

			SelectPanel(MenuActions[index], index);
		}
		Visible = !Visible;
		GetTree().Paused = Visible;
	}
}