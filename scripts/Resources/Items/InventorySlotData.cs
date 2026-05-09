using Godot;


[GlobalClass]
public partial class InventorySlotData : Resource
{
    [Export] public ItemData Item;
    [Export] public int Quantity;
     public bool IsEmpty => Item == null || Quantity <= 0;
    /*
       

        public bool CanStack(ItemData item)
        {
            return Item == item && Quantity < item.MaxStack;
        }
        */
}