using Godot;
using System;
using System.Collections.Generic;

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
		foreach (var slot in Slots)
		{
			if (slot.IsEmpty && item is ItemData)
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
				{
					PlayerEventBus.Instance.EmitInventoryChanged();
					return true;
				}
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

	public void UseItem(ItemData item, bool IsPrimary = true)
	{
		if (item == null)
			return;

		bool consumed = false;

		if (item.UsageType == UsageType.Consumable)
		{

			if (item.Modifiers != null)
			{
				foreach (var mod in item.Modifiers)
				{
					PlayerStats?.AddModifier(mod);
					consumed = true;
				}
			}
			else
			{
				consumed = item.GameEffect.Apply(PlayerObject);

			}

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

		if (consumed)
		{
			RemoveItem(item, 1);
		}
	}



}
