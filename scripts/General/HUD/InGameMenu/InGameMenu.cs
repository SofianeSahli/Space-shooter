using Godot;
using System;

public partial class InGameMenu : CanvasLayer
{
	private TabContainer tabs;

	public override void _Ready()
	{
		tabs = GetNode<TabContainer>("Control/TabContainer");
		ProcessMode = ProcessModeEnum.Always;
		Visible = false;
	}

	public override void _Input(InputEvent @event)
	{
		// Toggle full menu (you can change this action name)
		/*	if (Input.IsActionJustPressed("Menu"))
			{
				ToggleMenu();
			}
	*/
		// Example: open map directly
		if (Input.IsActionJustPressed("Map"))
		{
			OpenTab(0); // assuming Map is tab index 2
		}
	}

	// 🔁 Toggle menu visibility
	public void ToggleMenu()
	{
		Visible = !Visible;
		GetTree().Paused = Visible;
	}

	// 🎯 Open a specific tab
	public void OpenTab(int index)
	{
		Visible = !Visible;
		tabs.CurrentTab = index;
		GetTree().Paused = Visible;
	}

	// 🎯 Convenient helpers (optional but clean)
	public void OpenSkills() => OpenTab(0);
	public void OpenCharacter() => OpenTab(1);
	public void OpenMap() => OpenTab(2);
}