
using UnityEngine;
using Game.Core;

namespace Game.Inventory
{
    public class Wallet : MonoBehaviour, IWallet
    {
        [SerializeField] private int startingBalance = 100;

        public int Balance { get; private set; }

        private void Awake()
        {
            Balance = Mathf.Max(0, startingBalance);
            GameEvents.RaiseCurrencyChanged(Balance);
        }

        public bool HasEnough(int amount)
        {
            return amount >= 0 && Balance >= amount;
        }

        public void AddCurrency(int amount)
        {
            if (amount <= 0 || Balance > int.MaxValue - amount)
                return;

            Balance += amount;

            Debug.Log("[Wallet] Added " + amount + ". New Balance: " + Balance);
            GameEvents.RaiseCurrencyChanged(Balance);
        }

        public bool SpendCurrency(int amount)
        {
            if (amount <= 0 || !HasEnough(amount))
                return false;

            Balance -= amount;

            Debug.Log("[Wallet] Spent " + amount + ". New Balance: " + Balance);
            GameEvents.RaiseCurrencyChanged(Balance);

            return true;
        }
    }
}
