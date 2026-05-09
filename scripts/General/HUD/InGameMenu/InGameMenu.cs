using Godot;
using System;

public partial class InGameMenu : CanvasLayer
{
	[ExportGroup("Navigation")]
	[Export] private MainMenuTopBar TopBar;

	[ExportGroup("Contents")]
	[Export] private Control MapContent;
	[Export] private Control SkillTreeContent;
	[Export] private Control InventoryContent;
	[Export] private Control CharacterContent;

	private Control[] contents;

	private int currentIndex = -1;
	private bool isOpen;

	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;

		contents = new[]
		{
			MapContent,
			SkillTreeContent,
			InventoryContent,
			CharacterContent
		};

		SetupContents();
		SetupTopBar();

		Visible = false;
	}

	public override void _Input(InputEvent @event)
	{
		if (Input.IsActionJustPressed("Map"))
		{
			if (!isOpen)
				OpenTab(0);
			else
				CloseMenu();
		}
	}

	private void SetupTopBar()
	{
		if (TopBar == null)
			return;

		TopBar.MapPressed += () => OpenTab(0);
		TopBar.SkillTreePressed += () => OpenTab(1);
		TopBar.InventoryPressed += () => OpenTab(2);
		TopBar.CharacterPressed += () => OpenTab(3);
	}

	private void SetupContents()
	{
		foreach (var content in contents)
		{
			if (content == null)
				continue;

			content.Visible = false;
			content.Modulate = new Color(1, 1, 1, 0);
			content.Scale = new Vector2(0.96f, 0.96f);
		}
	}

	public void ToggleMenu()
	{
		if (isOpen)
			CloseMenu();
		else
			OpenTab(0);
	}

	public void OpenTab(int index)
	{
		GD.Print($"Opening tab {index}");
		if (index < 0 || index >= contents.Length)
			return;

		Visible = true;
		isOpen = true;

		GetTree().Paused = true;

		ShowContent(index);

		currentIndex = index;
	}

	public void CloseMenu()
	{
		isOpen = false;

		GetTree().Paused = false;

		Visible = false;
	}

	private void ShowContent(int index)
	{
		for (int i = 0; i < contents.Length; i++)
		{
			var content = contents[i];

			if (content == null)
				continue;

			if (i == index)
			{
				ShowAnimated(content);
			}
			else
			{
				HideContent(content);
			}
		}
	}

	private void ShowAnimated(Control content)
	{
		if (content.HasMeta("tween"))
		{
			var oldTween = content.GetMeta("tween").As<Tween>();

			if (oldTween != null && oldTween.IsValid())
				oldTween.Kill();

			content.RemoveMeta("tween");
		}

		content.Visible = true;

		content.Modulate = new Color(1, 1, 1, 0);
		content.Scale = new Vector2(0.96f, 0.96f);

		Tween tween = CreateTween();

		tween.SetEase(Tween.EaseType.Out);
		tween.SetTrans(Tween.TransitionType.Cubic);

		content.SetMeta("tween", tween);

		tween.TweenProperty(content, "modulate:a", 1f, 0.18f);

		tween.Parallel()
			.TweenProperty(content, "scale", Vector2.One, 0.22f);

		tween.Finished += () =>
		{
			if (content.HasMeta("tween"))
				content.RemoveMeta("tween");
		};
	}

	private void HideContent(Control content)
	{
		content.Visible = false;

		if (content.HasMeta("tween"))
		{
			var oldTween = content.GetMeta("tween").As<Tween>();

			if (oldTween != null && oldTween.IsValid())
				oldTween.Kill();

			content.RemoveMeta("tween");
		}
	}
}