
using UnityEngine;

namespace Game.Inventory
{
    public class InventoryTest : MonoBehaviour
    {
        [SerializeField] private Inventory inventory;

        private void Start()
        {
            if (inventory == null)
            {
                Debug.LogError("[InventoryTest] Inventory is not assigned.");
                return;
            }

            Debug.Log("Starting Red Keys: " + inventory.GetItemCount("key_red"));

            bool added = inventory.AddItem("coin", 10);
            Debug.Log("Add 10 Coins: " + added);
            Debug.Log("Total Coins: " + inventory.GetItemCount("coin"));

            bool hasCoins = inventory.HasItem("coin", 10);
            Debug.Log("Has 10 Coins: " + hasCoins);

            bool removed = inventory.RemoveItem("coin", 5);
            Debug.Log("Remove 5 Coins: " + removed);
            Debug.Log("Remaining Coins: " + inventory.GetItemCount("coin"));

            bool hasRedKey = inventory.HasItem("key_red");
            Debug.Log("Has Red Key: " + hasRedKey);
        }
    }
}
