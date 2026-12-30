
using UnityEngine;

namespace Game.Inventory
{
    public class WalletTest : MonoBehaviour
    {
        [SerializeField] private Wallet wallet;

        private void Start()
        {
            if (wallet == null)
            {
                Debug.LogError("[WalletTest] Wallet is not assigned.");
                return;
            }

            Debug.Log("Starting Balance: " + wallet.Balance);

            wallet.AddCurrency(50);

            Debug.Log("After Adding 50: " + wallet.Balance);

            wallet.SpendCurrency(30);

            Debug.Log("After Spending 30: " + wallet.Balance);

            bool result = wallet.SpendCurrency(500);

            Debug.Log("Can Spend 500: " + result);
            Debug.Log("Final Balance: " + wallet.Balance);
        }
    }
}
