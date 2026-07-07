using Godot;

public partial class InGameMenu : CanvasLayer
{
	[ExportGroup("Navigation")]
	[Export] private MainMenuTopBar TopBar;

	private Godot.Collections.Array<Control> contents = new();

	private int currentIndex = -1;
	private bool isOpen;

	private static readonly NodePath ContentContainerPath =
		"Control/VBoxContainer/MainBody";


	public override void _Ready()
	{
		ProcessMode = ProcessModeEnum.Always;
		SetupContentsFromPanel();
		SetupTopBar();
		Visible = false;
	}


	private void SetupContentsFromPanel()
	{
		contents.Clear();

		Control container = GetNode<PanelContainer>(ContentContainerPath);
		foreach (Node child in container.GetChildren())
		{
			if (child is Control control && IsInstanceValid(control))
			{
				GD.Print($"Adding child {control.Name} to contents.");
				contents.Add(control);
			}
		}

		SetupContents();

	}


	private void SetupContents()
	{
		foreach (Control content in contents)
		{
			if (content == null || !IsInstanceValid(content))
			{
				GD.PrintErr("Invalid content detected.");
				continue;
			}
			content.Visible = false;
			content.Modulate = new Color(1, 1, 1, 0);
			content.Scale = new Vector2(0.96f, 0.96f);
		}
	}


	private void SetupTopBar()
	{
		if (TopBar == null)
		{
			return;
		}

		TopBar.MapPressed += () =>
		{
			OpenTab(0);
		};

		TopBar.SkillTreePressed += () =>
		{
			OpenTab(1);
		};

		TopBar.InventoryPressed += () =>
		{
			OpenTab(2);
		};

		TopBar.CharacterPressed += () =>
		{
			OpenTab(3);
		};

		TopBar.ShopPressed += () =>
		{
			OpenTab(4);
		};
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


	public void OpenTab(int index)
	{
		if (index < 0 || index >= contents.Count)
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
		for (int i = 0; i < contents.Count; i++)
		{
			Control content = contents[i];
			if (i == index)
				ShowAnimated(content);
			else
				HideContent(content);
		}
	}


	private void ShowAnimated(Control content)
	{
		GD.Print($"Showing content {content.Name} with animation.");
		content.Visible = true;
		content.Modulate = new Color(1, 1, 1, 0);
		content.Scale = new Vector2(0.96f, 0.96f);
		Tween tween = CreateTween();
		tween.SetEase(Tween.EaseType.Out);
		tween.SetTrans(Tween.TransitionType.Cubic);
		tween.TweenProperty(
			content,
			"modulate:a",
			1f,
			0.18f
		);
		tween.Parallel().TweenProperty(
			content,
			"scale",
			Vector2.One,
			0.22f
		);
	}


	private void HideContent(Control content)
	{
		GD.Print($"Hiding content {content.Name}.");
		content.Visible = false;
		content.Modulate = new Color(1, 1, 1, 0);
		content.Scale = new Vector2(0.96f, 0.96f);
	}
}