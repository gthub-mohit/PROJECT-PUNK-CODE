using UnityEngine;

namespace Game.Core.Fakes
{
    // Sirf testing ke liye kaam-chalau wallet.
    public class FakeWallet : MonoBehaviour, IWallet
    {
        [SerializeField] private int startingBalance = 100;

        public int Balance { get; private set; }

        private void Awake()
        {
            Balance = startingBalance;
        }

        public bool HasEnough(int amount) => Balance >= amount;

        public void AddCurrency(int amount)
        {
            if (amount <= 0) return;
            Balance += amount;
            Debug.Log($"[FakeWallet] Added {amount}. New Balance: {Balance}");
            GameEvents.RaiseCurrencyChanged(Balance);
        }

        public bool SpendCurrency(int amount)
        {
            if (amount <= 0 || !HasEnough(amount)) return false;
            Balance -= amount;
            Debug.Log($"[FakeWallet] Spent {amount}. New Balance: {Balance}");
            GameEvents.RaiseCurrencyChanged(Balance);
            return true;
        }
    }
}