
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Game.Inventory;

public class InventoryTests
{
    private GameObject inventoryObject;
    private Inventory inventory;
    private ItemSO coin;
    private ItemSO key;

    [SetUp]
    public void SetUp()
    {
        coin = ScriptableObject.CreateInstance<ItemSO>();
        coin.itemId = "coin";
        coin.maxStackSize = 5;

        key = ScriptableObject.CreateInstance<ItemSO>();
        key.itemId = "key_red";
        key.maxStackSize = 1;

        inventoryObject = new GameObject("TestInventory");
        inventory = inventoryObject.AddComponent<Inventory>();

        inventory.InitializeForTesting(2, new List<ItemSO> { coin, key });
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(inventoryObject);
        Object.DestroyImmediate(coin);
        Object.DestroyImmediate(key);
    }

    [Test]
    public void AddItem_ShouldStackItemsCorrectly()
    {
        Assert.IsTrue(inventory.AddItem("coin", 3));
        Assert.IsTrue(inventory.AddItem("coin", 4));
        Assert.AreEqual(7, inventory.GetItemCount("coin"));
        Assert.AreEqual(2, inventory.GetUsedSlots());
    }

    [Test]
    public void AddItem_ShouldRejectWhenInventoryIsFull()
    {
        Assert.IsTrue(inventory.AddItem("key_red", 1));
        Assert.IsTrue(inventory.AddItem("coin", 5));
        Assert.IsFalse(inventory.AddItem("key_red", 1));
        Assert.AreEqual(1, inventory.GetItemCount("key_red"));
        Assert.AreEqual(5, inventory.GetItemCount("coin"));
        Assert.AreEqual(2, inventory.GetUsedSlots());
    }

    [Test]
    public void RemoveItem_ShouldRemoveCorrectQuantity()
    {
        Assert.IsTrue(inventory.AddItem("coin", 5));
        Assert.IsTrue(inventory.RemoveItem("coin", 2));
        Assert.AreEqual(3, inventory.GetItemCount("coin"));
        Assert.IsFalse(inventory.RemoveItem("coin", 4));
        Assert.AreEqual(3, inventory.GetItemCount("coin"));
    }
}
