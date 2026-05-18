using Godot;
using System;

public partial class ItemDetails : VBoxContainer
{
	public ItemData itemData { get; private set; } = null;
	[ExportGroup("UI Nodes")]
	[Export] public Label NameLabel;
	[Export] public Label DescriptionLabel;
	[Export] public Label SellPriceLabel;
	[Export] public PanelContainer panel;
	[Export] public TextureRect IconTextureRect;
	[Export] private Texture2D DefaultIcon;
	[Export] private Label EmptyLabel;

	public void SetItemData(ItemData data)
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
			return;
		}

		NameLabel.Text = itemData.Name;
		DescriptionLabel.Text = itemData.Description;
		SellPriceLabel.Text = $"{itemData.SellPrice}";

		if (itemData.Icon != null)
		{

			IconTextureRect.Texture = itemData.Icon;
		}

	}
}
