using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Inventory : Node
{
	[Export] public int Size = 20;

	[Export]
	public InventorySlotData[] Slots = new InventorySlotData[20];
	private PlayerObject PlayerObject;
	private PlayerStats PlayerStats;
	private Canon Canon;
	private HealthIndicator HealthIndicator;
	public HashSet<AmmoData> AvailableAmmos;

	public override void _Ready()
	{
		PlayerObject = PlayerEventBus.Instance.GetPlayerObject();
		if (PlayerObject == null)
		{
			GD.PrintErr("PlayerObject not found!");
			return;
		}
		PlayerStats = PlayerObject.GetNode<PlayerStats>("PlayerStats");
		HealthIndicator = PlayerObject.GetNodeOrNull<HealthIndicator>("HealthIndicator");
		Canon = PlayerObject.GetNodeOrNull<Canon>("Canon");
		if (Slots == null || Slots.Length != Size)
		{
			var newSlots = new InventorySlotData[Size];
			for (int i = 0; i < Size; i++)
			{
				newSlots[i] = i < (Slots?.Length ?? 0) && Slots[i] != null
					? Slots[i]
					: new InventorySlotData();
			}
			Slots = newSlots;
		}
		else
		{
			for (int i = 0; i < Size; i++)
			{
				if (Slots[i] == null)
					Slots[i] = new InventorySlotData();
			}
		}

		PlayerEventBus.Instance.EmitInventoryChanged();
	}

	public bool AddItem(ItemData item, int amount = 1)
	{
		if (item == null)
			return false;

		var alreadyInInventory = Slots.FirstOrDefault(
			slot => slot != null &&
					slot.Item != null &&
					slot.Item.Id == item.Id
		);

		if (alreadyInInventory != null)
		{
			alreadyInInventory.Quantity += amount;
			PlayerEventBus.Instance?.EmitItemPicked(
				Array.IndexOf(Slots, alreadyInInventory),
				item, true
			);

			return true;
		}

		for (int i = 0; i < Slots.Length; i++)
		{
			var slot = Slots[i];

			if (slot == null)
				continue;

			if (slot.IsEmpty)
			{
				slot.Item = item;
				slot.Quantity = amount;
				PlayerEventBus.Instance?.EmitItemPicked(i, item, false);
				return true;
			}
		}

		return false;
	}

	public int RemoveItem(ItemData item, int amount = 1)
	{
		foreach (var slot in Slots)
		{
			if (slot.Item == item)
			{
				int toRemove = slot.Quantity;
				if (amount > 0)
					toRemove = Mathf.Min(slot.Quantity, amount);

				slot.Quantity -= toRemove;

				if (slot.Quantity <= 0)
				{
					slot.Item = null;
					slot.Quantity = 0;
				}
				PlayerEventBus.Instance.EmitInventoryChanged();
				return slot.Quantity;
			}
		}

		return 0;
	}

	private int GetQuantity(ItemData item)
	{
		foreach (var slot in Slots)
		{
			if (slot != null && slot.Item == item)
				return slot.Quantity;
		}
		return 0;
	}

	public int UseItem(ItemData item, bool IsPrimary = true)
	{
		if (item == null)
			return 0;


		if (item.UsageType == UsageType.Consumable)
		{

			bool used = false;

			if (item.Modifiers != null && item.Modifiers.Count > 0)
			{
				foreach (var mod in item.Modifiers)
				{
					PlayerStats?.AddModifier(mod);
				}
				used = true;
			}

			if (item.GameEffect != null)
				used |= item.GameEffect.Apply(PlayerObject);

			if (!used)
				return GetQuantity(item); // effect did not apply (e.g. wrong ammo): keep the item
			return RemoveItem(item, 1);
		}
		else
		{

			if (item.AmmoData != null && Canon != null)
			{
				if (IsPrimary)
					PlayerEventBus.Instance.EmitPrimaryLoadOutChanged(item.AmmoData);
				else
					PlayerEventBus.Instance.EmitSecondaryLoadOutChanged(item.AmmoData);
			}
		}
		return 1;
	}

}
