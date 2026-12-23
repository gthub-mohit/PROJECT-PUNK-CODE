namespace Game.Core
{
    // Jo bhi feature save/load hona hai, wo is interface ko implement karega.
    // Day 30 ke save test ke waqt rework na karna pade, isliye ye Day 1 se hi hai.
    public interface ISaveable
    {
        // Har object ki ek unique pehchan (duplicate ID se bachne ke liye OnValidate mein generate karo)
        string SaveId { get; }

        // Save karte waqt object apni current state JSON string mein return karega
        string CaptureState();

        // Load karte waqt wahi JSON string wapas milengi state restore karne ke liye
        void RestoreState(string stateJson);
    }
}