namespace Game.Core
{
    // Inventory system ka common rule.
    // Jab tak asli Inventory ready nahi hota, sab FakeInventory use karenge.
    public interface IInventory
    {
        bool HasItem(string itemId, int quantity = 1);
        bool AddItem(string itemId, int quantity = 1);
        bool RemoveItem(string itemId, int quantity = 1);
    }
}