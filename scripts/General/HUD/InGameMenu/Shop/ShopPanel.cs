using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class ShopPanel : Control, IFilterSignalReciever
{
    public ShopItem[] CurrentItems = Array.Empty<ShopItem>();
    private ShopItem[] FilteredItems = Array.Empty<ShopItem>();
    private readonly Dictionary<string, Func<ShopItem, bool>> Filters = new();
    [Export] private VBoxContainer VBoxContainer;
    [Export] private PackedScene ShopItemPanelScene;
    [Export] private FilterButtonsContainer FilterButtonsContainer;
    [Export] private Button CancelButton;
    [Export] private Label MoneyLabel;
    [Export] private AcceptDialog ErrorDialog;
    public bool IsBuy = true;
    private Inventory Inventory;

    public override void _Ready()
    {
        Inventory = PlayerEventBus.Instance?
            .GetPlayerObject()
            .GetNode<Inventory>("Inventory");

        InitializeFilters();
        FilteredItems = CurrentItems;
        FilterButtonsContainer.FilterSelected += OnFilterSelected;
        CancelButton.Pressed += OnCancelPressed;
        PlayerEventBus.Instance.CashUpdated += CashUpdated;
        CashUpdated();
        RefreshUI();
    }

    public override void _ExitTree()
    {
        CancelButton.Pressed -= OnCancelPressed;
        FilterButtonsContainer.FilterSelected -= OnFilterSelected;
        PlayerEventBus.Instance.CashUpdated -= CashUpdated;

        base._ExitTree();
    }

    private void InitializeFilters()
    {
        Filters.Clear();
        Filters["all"] = _ => true;
        Filters["weapon"] = item =>
            item.CurrentItem?.AmmoData != null;
        Filters["ammo"] = item =>
            item.CurrentItem?.GameEffect is AddAmmoGameEffectData &&
            item.CurrentItem.UsageType == UsageType.Consumable;
        Filters["Consumable"] = item =>
            item.CurrentItem?.UsageType == UsageType.Consumable &&
            item.CurrentItem.GameEffect is not AddAmmoGameEffectData;
    }

    public void OnFilterSelected(string filter)
    {
        if (!Filters.TryGetValue(filter, out var predicate))
            predicate = Filters["all"];

        FilteredItems = CurrentItems
            .Where(predicate)
            .ToArray();

        RefreshUI();
    }

    private void RefreshUI()
    {
        foreach (Node child in VBoxContainer.GetChildren())
            child.QueueFree();

        int visibleIndex = 0;

        for (int i = 0; i < FilteredItems.Length; i++)
        {
            var shopItem = FilteredItems[i];

            if (shopItem.Amount <= 0)
                continue;

            var panel = ShopItemPanelScene.Instantiate<ShopListItem>();
            panel.IsBuy = IsBuy;
            panel.Index = i;
            panel.SetUp(shopItem);
            panel.SubmitClicked += (index, quantity) =>
                OnItemSubmitted(index, quantity, panel);

            VBoxContainer.AddChild(panel);
            panel.PlayAppearAnimation(visibleIndex * 0.2f);
             visibleIndex++;
        }
    }

    private void OnItemSubmitted(int index, int quantity, ShopListItem panel)
    {
        if (index < 0 || index >= FilteredItems.Length)
            return;

        var selectedItem = FilteredItems[index];

        if (selectedItem.Amount < quantity)
            return;

        var Price = !IsBuy == true ? selectedItem.CurrentItem.PurchasePrice : selectedItem.CurrentItem.SellPrice;
        int totalPrice = Price * quantity;

        if (IsBuy)
        {
            if (!TryPurchase(totalPrice))
                return;

            Inventory?.AddItem(selectedItem.CurrentItem, quantity);
        }
        else
        {
            GameManager.Instance.UpdateCash(totalPrice);
            Inventory?.RemoveItem(selectedItem.CurrentItem, quantity);
        }

        panel.UpdateQuantity();
    }

    private bool TryPurchase(int price)
    {
        if (GameManager.Instance.Cash < price)
        {
            ShowError("Not enough Space Dinars to complete the purchase.");
            return false;
        }
        GameManager.Instance.UpdateCash(-price);
        return true;
    }

    private void ShowError(string message)
    {
        ErrorDialog.DialogText = message;
        ErrorDialog.PopupCentered();
    }

    private void CashUpdated()
    {
        if (!GodotObject.IsInstanceValid(MoneyLabel))
            return;

        MoneyLabel.Text = GameManager.Instance.Cash.ToString();
    }

    private void OnCancelPressed()
    {
        GetWindow().Hide();
    }
}