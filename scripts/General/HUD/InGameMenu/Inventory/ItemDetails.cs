using Godot;
using System;

public partial class ItemDetails : VBoxContainer
{
	public InventorySlotData itemData { get; private set; } = null;
	[ExportGroup("UI Nodes")]
	[Export] public Label NameLabel;
	[Export] public Label DescriptionLabel;
	[Export] public Label SellPriceLabel;
	[Export] public PanelContainer panel;
	[Export] public TextureRect IconTextureRect;
	[Export] private Texture2D DefaultIcon;
	[Export] private Label EmptyLabel;
	[Export] private Label QuantityLabel;

	public void SetItemData(InventorySlotData data)
	{
		itemData = data;
		UpdateUI();
	}
	private void UpdateUI()
	{
		panel.Visible = itemData == null;
		EmptyLabel.Visible = itemData == null;
		if (itemData == null)
		{
			NameLabel.Text = "";
			DescriptionLabel.Text = "";
			SellPriceLabel.Text = "";
			IconTextureRect.Texture = DefaultIcon;
			QuantityLabel.Text = "-";
			return;
		}

		NameLabel.Text = itemData.Item.Name;
		DescriptionLabel.Text = itemData.Item.Description;
		SellPriceLabel.Text = $"{itemData.Item.SellPrice}";
		QuantityLabel.Text = $"{itemData.Quantity}";

		if (itemData.Item.Icon != null)
		{
			IconTextureRect.Texture = itemData.Item.Icon;
		}

	}
}
