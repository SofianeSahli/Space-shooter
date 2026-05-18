using Godot;
using System.Collections.Generic;

public partial class InventoryMain : PanelContainer
{
	[Export] public GridContainer Grid;
	[Export] public PackedScene SlotPrefab;
	[Export] public ItemDetails DetailsPanel;
	private Inventory inventory;
	private readonly List<HoverablePanel> Slot = new();
	[ExportGroup("Information Area")]
	[Export] private HSlider WeightSlider;
	[Export] private Label WeightLabel;
	[ExportGroup("Actions buttons")]
	[Export] private Button DropButton, UseButton, EquipePrimaryButton, EquipeSecondaryButton;
	private ItemData EquippedPrimaryItem;
	private ItemData EquippedSecondaryItem;
	public override void _Ready()
	{
		var player = PlayerEventBus.Instance.GetPlayerObject();

		if (player == null)
		{
			GD.PrintErr("PlayerObject not found!");
			return;
		}
		inventory = player.GetNodeOrNull<Inventory>("Inventory");

		if (inventory == null)
		{
			GD.PrintErr("Inventory node not found!");
			return;
		}
		BuildSlots();
		RefreshAll();
		UseButton.Visible = false;
		EquipePrimaryButton.Visible = false;
		EquipeSecondaryButton.Visible = false;
		PlayerEventBus.Instance.InventoryChanged += RefreshAll;
		DropButton.Pressed += OnDropPressed;
		UseButton.Pressed += OnUsePressed;
		EquipePrimaryButton.Pressed += OnEquipePrimaryPressed;
		EquipeSecondaryButton.Pressed += OnEquipeSecondaryPressed;
	}


	private void BuildSlots()
	{
		if (Grid == null || SlotPrefab == null)
		{
			GD.PrintErr("InventoryMain: Missing Grid or SlotPrefab!");
			return;
		}

		Slot.Clear();

		for (int i = 0; i < inventory.Slots.Length; i++)
		{
			var ui = SlotPrefab.Instantiate<HoverablePanel>();

			Grid.AddChild(ui);
			Slot.Add(ui);
			ui.Clicked += OnSlotClicked;
		}
	}

	private void OnEquipePrimaryPressed()
	{
		if (DetailsPanel.itemData == null)
			return;
		inventory.UseItem(DetailsPanel.itemData, true);
		SetItemInUsage(
			DetailsPanel.itemData,
			true
		);
	}
	
	private void OnEquipeSecondaryPressed()
	{
		if (DetailsPanel.itemData == null)
			return;
		inventory.UseItem(DetailsPanel.itemData, false);
		SetItemInUsage(DetailsPanel.itemData, false);
	}

	private void RefreshAll()
	{
		GD.Print("Refreshing inventory UI...");
		if (inventory == null || inventory.Slots == null)
			return;

		if (Slot.Count != inventory.Slots.Length)
		{
			GD.PrintErr($"Mismatch UI({Slot.Count}) vs Slots({inventory.Slots.Length})");
			return;
		}
		WeightSlider.Value = 0;
		for (int i = 0; i < Slot.Count; i++)
		{
			var ui = Slot[i];
			var slot = inventory.Slots[i];

			if (ui == null)
				continue;

			if (slot == null || slot.Item == null)
			{
				ui.SetUpIcon(null);
				continue;
			}
			WeightSlider.Value += 1;
			ui.SetUpIcon(slot.Item.Icon);
		}
		WeightLabel.Text = $"Used Slots: {WeightSlider.Value}/{inventory.Slots.Length}";
	}

	private void OnSlotClicked(HoverablePanel panel)
	{
		UseButton.Visible = false;
		EquipePrimaryButton.Visible = false;
		EquipeSecondaryButton.Visible = false;

		if (panel == null || DetailsPanel == null || inventory == null)
			return;

		int index = Slot.IndexOf(panel);
		if (index < 0 || index >= inventory.Slots.Length)
			return;

		var slot = inventory.Slots[index];
		if (slot == null || slot.Item == null)
			return;
		UseButton.Visible = slot.Item.AmmoData == null;
		EquipePrimaryButton.Visible = slot.Item.AmmoData != null;
		EquipeSecondaryButton.Visible = slot.Item.AmmoData != null;
		DetailsPanel.SetItemData(slot.Item);
	}

	public override void _ExitTree()
	{
		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.InventoryChanged -= RefreshAll;
			DropButton.Pressed -= OnDropPressed;
			UseButton.Pressed -= OnUsePressed;
			EquipePrimaryButton.Pressed -= OnEquipePrimaryPressed;
			EquipeSecondaryButton.Pressed -= OnEquipeSecondaryPressed;
		}

		foreach (var ui in Slot)
		{
			if (ui == null)
				continue;
			ui.Clicked -= OnSlotClicked;
		}
		Slot.Clear();
	}

	private void OnDropPressed()
	{
		GD.Print("Drop button pressed!");
		// Implement drop logic here
	}

	private void OnUsePressed()
	{
		if (DetailsPanel.itemData != null)
		{
			inventory.UseItem(DetailsPanel.itemData);
			RemoveUsedItem(DetailsPanel.itemData);
			DetailsPanel.SetItemData(null);
		}
	}

	private void RemoveUsedItem(ItemData item)
	{
		foreach (var slot in inventory.Slots)
		{
			if (slot.Item == item)
			{
				slot.Quantity -= 1;
				if (slot.Quantity <= 0)
					slot.Item = null;
				return;
			}
		}
	}

	private void SetItemInUsage(ItemData item, bool isPrimary)
	{
		if (isPrimary)
			EquippedPrimaryItem = item;
		else
			EquippedSecondaryItem = item;

		for (int i = 0; i < inventory.Slots.Length; i++)
		{
			var slot = inventory.Slots[i];

			if (slot == null || slot.Item == null)
			{
				Slot[i].SetSelected(false, false);
				continue;
			}

			bool isPrimaryEquipped =
				slot.Item == EquippedPrimaryItem;

			bool isSecondaryEquipped =
				slot.Item == EquippedSecondaryItem;

			Slot[i].SetSelected(
				isPrimaryEquipped,
				isSecondaryEquipped
			);
		}
	}
}