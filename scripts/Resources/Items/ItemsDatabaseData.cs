using Godot;
using System.Collections.Generic;

[GlobalClass]
public partial class ItemsDatabaseData : Resource
{
    [Export] public ItemData[] AllItems;

    private Dictionary<string, ItemData> items = new();

    public void Build()
    {
        items.Clear();

        foreach (var item in AllItems)
        {
            if (item == null) continue;
            items[item.Id] = (ItemData)item.Duplicate(true);
        }
    }

    public ItemData Get(string id)
    {
        return items.TryGetValue(id, out var item) ? item : null;
    }
}