using Godot;
using System.Collections.Generic;

public partial class InventoryMain : PanelContainer
{
	[Export] public GridContainer Grid;
	[Export] public PackedScene SlotPrefab;
	[Export] public ItemDetails DetailsPanel;

	private Inventory inventory;
	private readonly List<HoverablePanel> slotUIs = new();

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
		PlayerEventBus.Instance.InventoryChanged += RefreshAll;
	}


	private void BuildSlots()
	{
		if (Grid == null || SlotPrefab == null)
		{
			GD.PrintErr("InventoryMain: Missing Grid or SlotPrefab!");
			return;
		}

		slotUIs.Clear();

		for (int i = 0; i < inventory.Slots.Length; i++)
		{
			var ui = SlotPrefab.Instantiate<HoverablePanel>();
			Grid.AddChild(ui);
			slotUIs.Add(ui);
			ui.Clicked += OnSlotClicked;
		}
	}

	private void RefreshAll()
	{
		if (inventory == null || inventory.Slots == null)
			return;

		if (slotUIs.Count != inventory.Slots.Length)
		{
			GD.PrintErr($"Mismatch UI({slotUIs.Count}) vs Slots({inventory.Slots.Length})");
			return;
		}

		for (int i = 0; i < slotUIs.Count; i++)
		{
			var ui = slotUIs[i];
			var slot = inventory.Slots[i];

			if (ui == null)
				continue;

			if (slot == null || slot.Item == null)
			{
				ui.SetUpIcon(null);
				continue;
			}

			ui.SetUpIcon(slot.Item.Icon);
		}
	}

	private void OnSlotClicked(HoverablePanel panel)
	{

		if (panel == null || DetailsPanel == null || inventory == null)
			return;

		int index = slotUIs.IndexOf(panel);
		if (index < 0 || index >= inventory.Slots.Length)
			return;

		var slot = inventory.Slots[index];
		if (slot == null || slot.Item == null)
			return;

		GD.Print(slot.Item);
		DetailsPanel.SetItemData(slot.Item);
	}

	public override void _ExitTree()
	{
		if (PlayerEventBus.Instance != null)
		{
			PlayerEventBus.Instance.InventoryChanged -= RefreshAll;
		}

		foreach (var ui in slotUIs)
		{
			if (ui == null)
				continue;
			ui.Clicked -= OnSlotClicked;
		}
		slotUIs.Clear();
	}
}