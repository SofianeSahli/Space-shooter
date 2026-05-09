using Godot;
using System;
using System.Collections.Generic;

public partial class Inventory : Node
{
	[Export] public int Size = 20;
	[Export]
	public InventorySlotData[] Slots = new InventorySlotData[20];

	public override void _Ready()
	{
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
		foreach (var slot in Slots)
		{
			if (slot.IsEmpty)
			{
				slot.Item = item;

				int toAdd = amount;
				slot.Quantity = toAdd;

				amount -= toAdd;

				if (amount <= 0)
					return true;
			}
		}

		return amount <= 0;
	}

	public bool RemoveItem(ItemData item, int amount = 1)
	{
		foreach (var slot in Slots)
		{
			if (slot.Item == item)
			{
				int toRemove = Mathf.Min(slot.Quantity, amount);

				slot.Quantity -= toRemove;
				amount -= toRemove;

				if (slot.Quantity <= 0)
				{
					slot.Item = null;
					slot.Quantity = 0;
				}

				if (amount <= 0)
					return true;
			}
		}

		return false;
	}

	public int Count(ItemData item)
	{
		int total = 0;

		foreach (var slot in Slots)
		{
			if (slot.Item == item)
				total += slot.Quantity;
		}

		return total;
	}
}
