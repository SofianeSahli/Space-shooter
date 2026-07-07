using Godot;
using Godot.Collections;
using System.Collections.Generic;

public partial class ShopMain : Control
{
	ShopItems ShopItems = new ShopItems();
	[Export]
	HoverablePanel BuyPanel, SellPanel, ExitShopPanel;
	[Export]
	public Array<Texture2D> ShopIcons;
	[Export] PackedScene ShopPanelScene;
	[Export] Window ShopDialog;
	[Export] PanelContainer RootContainer;
	private ShopPanel CurrentShopPanel;

	public override void _Ready()
	{
		BuyPanel.SetUpIcon(ShopIcons[0]);
		SellPanel.SetUpIcon(ShopIcons[1]);
		ExitShopPanel.SetUpIcon(ShopIcons[2]);
		BuyPanel.Label.Text = "Buy";
		SellPanel.Label.Text = "Sell";
		ExitShopPanel.Label.Text = "Exit";
		BuyPanel.Clicked += (panel) => OpenShop(panel, true);
		SellPanel.Clicked += (panel) => OpenShop(panel, false);
		SetUpShopDialog();
	}

	private void SetUpShopDialog()
	{
		ShopDialog.Size = new Vector2I(900, 600);
		ShopDialog.Borderless = true;
		ShopDialog.TransparentBg = true;
		ShopDialog.Transparent = true;
		ShopDialog.Unresizable = true;
	}

	private void OpenShop(HoverablePanel Panel, bool IsBuy)
	{
		if (CurrentShopPanel != null)
			CurrentShopPanel.QueueFree();
		CurrentShopPanel = ShopPanelScene.Instantiate<ShopPanel>();
		CurrentShopPanel.CurrentItems = [];
		if (IsBuy)
		{
			ShopItems.CheckRefresh();
			CurrentShopPanel.CurrentItems = ShopItems.CurrentItem;
		}
		else
		{
			CurrentShopPanel.CurrentItems = ShopItems.PrepareItemsFromInventory();
		}
		CurrentShopPanel.IsBuy = IsBuy;
		RootContainer.AddChild(CurrentShopPanel);
		RootContainer.Scale = new Vector2(0.8f, 0.8f);
		RootContainer.Modulate = new Color(1, 1, 1, 0);
		ShopDialog.PopupCentered();
		var tween = CreateTween();
		tween.SetEase(Tween.EaseType.Out);
		tween.SetTrans(Tween.TransitionType.Cubic);
		tween.TweenProperty(RootContainer, "scale", Vector2.One, 0.2f);
		tween.Parallel().TweenProperty(RootContainer, "modulate:a", 1.0f, 0.2f);
	}


}
