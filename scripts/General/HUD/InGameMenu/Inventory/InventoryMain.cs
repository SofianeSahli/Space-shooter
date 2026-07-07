using Godot;
using System.Collections.Generic;

public partial class InventoryMain : PanelContainer, IFilterSignalReciever
{
	[Export] private FilterButtonsContainer FilterButtonsContainer;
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
		LinkSignals();
	}

	private void LinkSignals()
	{
		PlayerEventBus.Instance.InventoryChanged += RefreshAll;
		DropButton.Pressed += OnDropPressed;
		UseButton.Pressed += OnUsePressed;
		EquipePrimaryButton.Pressed += OnEquipePrimaryPressed;
		PlayerEventBus.Instance.ItemPicked += OnItemPicked;
		EquipeSecondaryButton.Pressed += OnEquipeSecondaryPressed;
		FilterButtonsContainer.FilterSelected += OnFilterSelected;
	}

	private void OnItemPicked(int index, ItemData item, bool Stacked)
	{
		if (item == null)
			return;

		if (index < 0 || index >= Slot.Count)
			return;

		var slot = inventory.Slots[index];

		if (slot == null || slot.Item == null)
			return;
		if (!Stacked)
		{
			WeightSlider.Value += 1;
			WeightLabel.Text = $"Used Slots: {WeightSlider.Value}/{inventory.Slots.Length}";
		}
		Slot[index].SetUpIcon(slot.Item.Icon);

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
		inventory.UseItem(DetailsPanel.itemData.Item, true);
		SetItemInUsage(
			DetailsPanel.itemData.Item,
			true
		);
	}

	private void OnEquipeSecondaryPressed()
	{
		if (DetailsPanel.itemData == null)
			return;
		inventory.UseItem(DetailsPanel.itemData.Item, false);
		SetItemInUsage(DetailsPanel.itemData.Item, false);
	}

	private void OnUsePressed()
	{
		if (DetailsPanel.itemData == null)
			return;
		int used = inventory.UseItem(DetailsPanel.itemData.Item);
		GD.Print(used);
		if (used <= 0)
		{
			ClearSelectionUI();

		}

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
		DetailsPanel.SetItemData(slot);
	}



	private void OnDropPressed()
	{
		var SelectedItem = DetailsPanel.itemData;
		if (SelectedItem == null)
			return;
		inventory.RemoveItem(DetailsPanel.itemData.Item, -1);
		ClearSelectionUI();
	}

	private void ClearSelectionUI()
	{
		DetailsPanel.SetItemData(null);
		UseButton.Visible = false;
		EquipePrimaryButton.Visible = false;
		EquipeSecondaryButton.Visible = false;
		WeightSlider.Value -= 1;
		WeightLabel.Text = $"Used Slots: {WeightSlider.Value}/{inventory.Slots.Length}";
		RefreshAll();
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


	private void FilterSlots(System.Func<InventorySlotData, bool> predicate)
	{
		for (int i = 0; i < inventory.Slots.Length; i++)
		{
			var inventorySlot = inventory.Slots[i];
			var uiSlot = Slot[i];

			if (inventorySlot == null || uiSlot == null)
			{
				continue;
			}
			bool shouldShow =

				predicate(inventorySlot);

			uiSlot.Visible = shouldShow;
		}
	}

	public void OnFilterSelected(string filter)
	{
		switch (filter)
		{
			case "all":
				FilterSlots(slot => true);
				break;

			case "weapon":
				FilterSlots(slot =>
					slot.Item != null &&
					slot.Item.AmmoData != null
				);
				break;

			case "ammo":
				FilterSlots(slot =>
					slot.Item != null &&
					slot.Item.GameEffect != null &&
					slot.Item.GameEffect is AddAmmoGameEffectData &&
					slot.Item.UsageType == UsageType.Consumable
				);
				break;

			case "Consumable":
				FilterSlots(slot =>
					slot.Item != null &&
					slot.Item.UsageType == UsageType.Consumable &&
					slot.Item.GameEffect is not AddAmmoGameEffectData
				);
				break;
		}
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
}