using Godot;
using System;

public partial class ItemDetails : VBoxContainer
{
	private ItemData itemData;
	[ExportGroup("UI Nodes")]
	[Export] public Label NameLabel;
	[Export] public Label DescriptionLabel;
	[Export] public Label SellPriceLabel;
	[Export] public PanelContainer panel; 
	[Export] public TextureRect IconTextureRect;

	public override void _Process(double delta)
	{
	}
	public void SetItemData(ItemData data)
	{
		itemData = data;
		UpdateUI();
	}
	private void UpdateUI()
	{
		GD.Print(itemData.Icon);
		panel.Visible = itemData == null;
		if (itemData == null)
		{
			NameLabel.Text = "";
			DescriptionLabel.Text = "";
			SellPriceLabel.Text = "";
			//PurchasePriceLabel.Text = "";
			//ModifiersLabel.Text = "";
			return;
		}

		NameLabel.Text = itemData.Name;
		DescriptionLabel.Text = itemData.Description;
		SellPriceLabel.Text = $"{itemData.SellPrice}";
	
		if (itemData.Icon != null)
		{
					GD.Print(itemData.Icon);

			IconTextureRect.Texture = itemData.Icon;
		}
	
	}
}
