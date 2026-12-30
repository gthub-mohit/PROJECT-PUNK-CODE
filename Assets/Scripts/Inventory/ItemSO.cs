
using UnityEngine;

namespace Game.Inventory
{
    [CreateAssetMenu(fileName = "NewItem", menuName = "Game/Inventory/Item")]
    public class ItemSO : ScriptableObject
    {
        public string itemId;
        public string itemName;

        [TextArea]
        public string description;

        [Min(1)]
        public int maxStackSize = 10;
    }
}
