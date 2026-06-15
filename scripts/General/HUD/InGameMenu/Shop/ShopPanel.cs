using Godot;
using System;

public partial class ShopPanel : Control
{
    public ItemData[] CurrentItems = [];

    [Export]
    public GridContainer ItemsGrid;

    [Export]
    public PackedScene ShopItemPanelScene;

    public override void _Ready()
    {
        RefreshUI();
    }

    private void RefreshUI()
    {
        foreach (Node child in ItemsGrid.GetChildren())
        {
            child.QueueFree();
        }

        foreach (var item in CurrentItems)
        {
            var panel = ShopItemPanelScene.Instantiate<HoverablePanel>();

            panel.SetUpIcon(item.Icon);

            panel.Clicked += _ => OnItemClicked(item);

            ItemsGrid.AddChild(panel);
        }
    }

    private void OnItemClicked(ItemData item)
    {
        GD.Print($"Selected item: {item.Name}");

        // Show item details
        // Update preview panel
        // Enable buy button
        // etc...
    }
}