using System.Collections.Generic;
using UnityEngine;

namespace Game.Core.Fakes
{
    // Sirf testing ke liye kaam-chalau inventory.
    // real inventory merge hone par isko hata denge.
    public class FakeInventory : MonoBehaviour, IInventory
    {
        [Header("Starting Items (For Testing)")]
        [SerializeField] private List<string> startingItems = new List<string> { "key_red" };

        private readonly Dictionary<string, int> items = new Dictionary<string, int>();

        private void Awake()
        {
            foreach (string id in startingItems)
            {
                AddItem(id, 1);
            }
        }

        public bool HasItem(string itemId, int quantity = 1)
        {
            return items.TryGetValue(itemId, out int count) && count >= quantity;
        }

        public bool AddItem(string itemId, int quantity = 1)
        {
            if (string.IsNullOrEmpty(itemId) || quantity <= 0) return false;

            if (items.ContainsKey(itemId))
                items[itemId] += quantity;
            else
                items[itemId] = quantity;

            Debug.Log($"[FakeInventory] Added {quantity}x {itemId}. Total: {items[itemId]}");
            GameEvents.RaiseItemChanged(itemId, items[itemId]);
            return true;
        }

        public bool RemoveItem(string itemId, int quantity = 1)
        {
            if (!HasItem(itemId, quantity)) return false;

            items[itemId] -= quantity;
            Debug.Log($"[FakeInventory] Removed {quantity}x {itemId}. Left: {items[itemId]}");
            GameEvents.RaiseItemChanged(itemId, items[itemId]);
            return true;
        }
    }
}