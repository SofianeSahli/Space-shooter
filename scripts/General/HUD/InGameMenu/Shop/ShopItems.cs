using System;
using System.Collections.Generic;
using System.Linq;

public class ShopItems
{
    public ItemData[] CurrentItems { get; private set; } = [];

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
        CurrentItems = GameManager.Instance.ItemsDatabase.ConsumableItems.OrderBy(_ => Random.Shared.Next())
        .Take(10)
        .ToArray();
        NextRefreshTime = DateTime.UtcNow.AddMinutes(30);
    }
}