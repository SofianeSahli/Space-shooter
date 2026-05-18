using Godot;
using System;

public partial class PickableItem : Area2D
{
	private Sprite2D IconSprite;
	public ItemData ItemData { get; private set; }

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;

	}

	public void Initialize(ItemData itemData)
	{
		ItemData = itemData;

		IconSprite.Texture = itemData.Icon;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is PlayerObject player)
		{
			player.GetNode<Inventory>("Inventory").AddItem(ItemData);

			QueueFree();
		}
	}
}
