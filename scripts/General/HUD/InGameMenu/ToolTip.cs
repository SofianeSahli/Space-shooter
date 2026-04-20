using Godot;
using System;

public partial class ToolTip : PanelContainer
{

	[Export]
	Label text ; 
	public void ShowTooltip(string text, Vector2 position)
	{
		Visible = true;
		GlobalPosition = position;

	}

	public void HideTooltip()
	{
		Visible = false;
	}
}
