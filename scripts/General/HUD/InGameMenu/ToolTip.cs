using Godot;
using System;

public partial class ToolTip : PanelContainer
{

	[Export]
	Label Title ; 
	
	[Export]
	Label Body ; 
	public void ShowTooltip( string text , string body)
	{
		Title.Text = text;
		Body.Text = body;
		Visible = true;
	}

	public void HideTooltip()
	{
		Visible = false;
	}
}
