using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class ItemsDatabaseData : Resource
{
    [Export] public ItemData[] ConsumableItems;
    [Export] public ItemData[] EquipablesItems;
    private Dictionary<string, ItemData> ConsumableItemsDict = new();
    private Dictionary<string, ItemData> EquipablesItemsDict = new();


    public void Build()
    {
        ConsumableItemsDict.Clear();
        EquipablesItemsDict.Clear();
        foreach (var item in ConsumableItems)
        {
            if (item == null) continue;
            ConsumableItemsDict[item.Id] = item;
        }
        foreach (var item in EquipablesItems)
        {
            {
                if (item == null) continue;
                EquipablesItemsDict[item.Id] = item;
            }
        }
    }

    public ItemData GetConsumable(string id)
    {
        return ConsumableItemsDict.TryGetValue(id, out var item) ? item : null;
    }

    public ItemData GetEquipable(string id)
    {
        return EquipablesItemsDict.TryGetValue(id, out var item) ? item : null;
    }
}