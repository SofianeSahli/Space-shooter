using Godot;
using System;

public partial class ToolTip : Control
{

	[Export]
	Label text ; 
    public void ShowTooltip(string text, Vector2 position)
    {
        Visible = true;
        GlobalPosition = position;
        GetNode<Label>("Label").Text = text;
    }

    public void HideTooltip()
    {
        Visible = false;
    }
}
