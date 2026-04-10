using Godot;

[GlobalClass]
public partial class BaseItemData : Resource
{
	[Export] public string Id;
	[Export] public string Name;
	[Export] public Texture2D Icon;
	[Export] public string Description;
}