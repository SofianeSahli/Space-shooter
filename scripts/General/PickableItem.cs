using Godot;
using System;

public partial class PickableItem : Area2D
{

	[Export]
	private Sprite2D IconSprite;
	[Export]
	private Timer Timer;
	public ItemData ItemData { get; private set; }
	[Export] private Sprite2D RingSprite;

	[Export] private float TargetSize = 48f;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		Timer.Timeout += QueueFree;
	}

	public override void _Process(double delta)
	{
		if (RingSprite != null)
		{
			RingSprite.Rotation += 1.5f * (float)delta;
		}
	}
	public void Initialize(ItemData itemData)
	{
		ItemData = itemData;
		Vector2 size = itemData.Icon.GetSize();
		float maxDimension = Mathf.Max(size.X, size.Y);
		float scaleFactor = TargetSize / maxDimension;
		IconSprite.Scale = Vector2.One * scaleFactor;
		IconSprite.Texture = itemData.Icon;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is PlayerObject player)
		{
			if (player.GetNode<Inventory>("Inventory").AddItem(ItemData))
				QueueFree(); // inventory full: leave it on the ground until the timer expires
		}
	}
}
