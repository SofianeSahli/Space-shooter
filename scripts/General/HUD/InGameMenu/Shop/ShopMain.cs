using Godot;
using Godot.Collections;
using System.Collections.Generic;

public partial class ShopMain : Control
{

	[Export]
	HoverablePanel BuyPanel, SellPanel, ExitShopPanel;
	[Export]
	public Array<Texture2D> ShopIcons;
	[Export] PackedScene ShopPanelScene;
	[Export] Window ShopDialog;
	[Export] PanelContainer RootContainer;
	private Control CurrentShopPanel;


	public override void _Ready()
	{
		BuyPanel.SetUpIcon(ShopIcons[0]);
		SellPanel.SetUpIcon(ShopIcons[1]);
		ExitShopPanel.SetUpIcon(ShopIcons[2]);
		BuyPanel.Label.Text = "Buy";
		SellPanel.Label.Text = "Sell";
		ExitShopPanel.Label.Text = "Exit";
		BuyPanel.Clicked += OpenShop;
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

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void OpenShop(HoverablePanel isBuy)
	{
		// Instance panel
		if (CurrentShopPanel != null)
			CurrentShopPanel.QueueFree();

		CurrentShopPanel = ShopPanelScene.Instantiate<Control>();
		RootContainer.AddChild(CurrentShopPanel);

		// Reset animation state
		RootContainer.Scale = new Vector2(0.8f, 0.8f);
		RootContainer.Modulate = new Color(1, 1, 1, 0);

		ShopDialog.PopupCentered();

		// Animate
		var tween = CreateTween();
		tween.SetEase(Tween.EaseType.Out);
		tween.SetTrans(Tween.TransitionType.Cubic);

		tween.TweenProperty(RootContainer, "scale", Vector2.One, 0.2f);
		tween.Parallel().TweenProperty(RootContainer, "modulate:a", 1.0f, 0.2f);
	}
}
