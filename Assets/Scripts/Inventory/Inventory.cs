
using System;
using System.Collections.Generic;
using UnityEngine;
using Game.Core;

namespace Game.Inventory
{
    [Serializable]
    public class InventoryStack
    {
        public string itemId;
        public int quantity;
    }

    [Serializable]
    public class StartingInventoryItem
    {
        public string itemId;
        public int quantity = 1;
    }

    public class Inventory : MonoBehaviour, IInventory
    {
        [SerializeField] private int capacity = 20;
        [SerializeField] private List<ItemSO> itemDefinitions = new List<ItemSO>();
        [SerializeField] private List<StartingInventoryItem> startingItems = new List<StartingInventoryItem>();

        private readonly List<InventoryStack> items = new List<InventoryStack>();
        private readonly Dictionary<string, ItemSO> itemLookup = new Dictionary<string, ItemSO>();

        private void Awake()
        {
            InitializeInventory();

            foreach (StartingInventoryItem startingItem in startingItems)
            {
                AddItem(startingItem.itemId, startingItem.quantity);
            }
        }

        private void InitializeInventory()
        {
            itemLookup.Clear();
            items.Clear();

            foreach (ItemSO definition in itemDefinitions)
            {
                if (definition == null ||
                    string.IsNullOrWhiteSpace(definition.itemId) ||
                    definition.maxStackSize <= 0)
                    continue;

                if (!itemLookup.ContainsKey(definition.itemId))
                {
                    itemLookup.Add(definition.itemId, definition);
                }
            }
        }

        public void InitializeForTesting(int testCapacity, List<ItemSO> testDefinitions)
        {
            capacity = testCapacity;
            itemDefinitions = testDefinitions;
            startingItems.Clear();

            itemLookup.Clear();
            items.Clear();

            foreach (ItemSO definition in testDefinitions)
            {
                if (definition == null ||
                    string.IsNullOrWhiteSpace(definition.itemId) ||
                    definition.maxStackSize <= 0)
                    continue;

                itemLookup[definition.itemId] = definition;
            }

            Debug.Log("[Inventory Test] Definitions loaded: " + itemLookup.Count);
        }

        public bool HasItem(string itemId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
                return false;

            return GetItemCount(itemId) >= quantity;
        }

        public bool AddItem(string itemId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
                return false;

            if (!itemLookup.TryGetValue(itemId, out ItemSO definition))
            {
                Debug.LogError("[Inventory] Item definition not found: " + itemId);
                return false;
            }

            int maxStack = definition.maxStackSize;
            int availableSpace = 0;

            foreach (InventoryStack stack in items)
            {
                if (stack.itemId == itemId)
                {
                    availableSpace += maxStack - stack.quantity;
                }
            }

            int remaining = quantity - Mathf.Min(quantity, availableSpace);
            int newSlotsRequired = Mathf.CeilToInt((float)remaining / maxStack);

            if (newSlotsRequired > capacity - items.Count)
            {
                Debug.Log("[Inventory] Inventory full!");
                return false;
            }

            remaining = quantity;

            foreach (InventoryStack stack in items)
            {
                if (stack.itemId == itemId && stack.quantity < maxStack)
                {
                    int amountToAdd = Mathf.Min(maxStack - stack.quantity, remaining);
                    stack.quantity += amountToAdd;
                    remaining -= amountToAdd;

                    if (remaining == 0)
                        break;
                }
            }

            while (remaining > 0)
            {
                int amountToAdd = Mathf.Min(maxStack, remaining);

                items.Add(new InventoryStack
                {
                    itemId = itemId,
                    quantity = amountToAdd
                });

                remaining -= amountToAdd;
            }

            GameEvents.RaiseItemChanged(itemId, GetItemCount(itemId));
            Debug.Log("[Inventory] Added " + quantity + "x " + itemId);

            return true;
        }

        public bool RemoveItem(string itemId, int quantity = 1)
        {
            if (!HasItem(itemId, quantity))
                return false;

            int remaining = quantity;

            for (int i = items.Count - 1; i >= 0; i--)
            {
                InventoryStack stack = items[i];

                if (stack.itemId == itemId)
                {
                    int amountToRemove = Mathf.Min(stack.quantity, remaining);
                    stack.quantity -= amountToRemove;
                    remaining -= amountToRemove;

                    if (stack.quantity == 0)
                        items.RemoveAt(i);

                    if (remaining == 0)
                        break;
                }
            }

            GameEvents.RaiseItemChanged(itemId, GetItemCount(itemId));
            Debug.Log("[Inventory] Removed " + quantity + "x " + itemId);

            return true;
        }

        public int GetItemCount(string itemId)
        {
            int total = 0;

            foreach (InventoryStack stack in items)
            {
                if (stack.itemId == itemId)
                    total += stack.quantity;
            }

            return total;
        }

        public int GetUsedSlots()
        {
            return items.Count;
        }
    }
}
