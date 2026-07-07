using System;
using System.Collections.Generic;
using System.Linq;
public class ShopItem
{
    public ItemData CurrentItem { get; }
    public int Amount { get; set; }

    public ShopItem(ItemData currentItem, int amount)
    {
        CurrentItem = currentItem;
        Amount = amount;
    }
}

public class ShopItems
{
    public ShopItem[] CurrentItem { get; private set; } = [];

    public DateTime NextRefreshTime { get; private set; }

    public void CheckRefresh()
    {
        if (DateTime.UtcNow >= NextRefreshTime)
        {
            Refresh();
        }
    }

    private void Refresh()
    {
        CurrentItem = GameManager.Instance.ItemsDatabase.ConsumableItems.OrderBy(_ => Random.Shared.Next())
        .Take(10)
       .Select(item => new ShopItem(item, Random.Shared.Next(1, 6)))
        .ToArray();
        NextRefreshTime = DateTime.UtcNow.AddMinutes(30);
    }

    public ShopItem[] PrepareItemsFromInventory()
    {
        var Inventory = PlayerEventBus.Instance?.GetPlayerObject().GetNode<Inventory>("Inventory");
        var currentItem = Inventory?.Slots
            .Where(slot => slot != null && !slot.IsEmpty)
            .Select(slot => new ShopItem(slot.Item, slot.Quantity))
            .ToArray() ?? Array.Empty<ShopItem>();
        return currentItem;
    }
}