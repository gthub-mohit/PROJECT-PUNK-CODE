namespace Game.Core
{
    // Paise / currency handle karne ka common rule.
    public interface IWallet
    {
        int Balance { get; }
        bool HasEnough(int amount);
        void AddCurrency(int amount);
        bool SpendCurrency(int amount);
    }
}