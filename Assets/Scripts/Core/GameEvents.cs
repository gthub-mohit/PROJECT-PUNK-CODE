using System;
using UnityEngine;

namespace Game.Core
{
    // Poore game ke liye ek simple message board.
    // Koi bhi script event bhej sakti hai (Raise) aur dusri script sun sakti hai (Subscribe).
    // Yaad rakhna: OnEnable mein subscribe karo aur OnDisable mein unsubscribe!
    public static class GameEvents
    {
        // Jab player kisi interactable cheez ki taraf dekhe (Prompt UI isko sunega)
        public static event Action<IInteractable> OnInteractionTargetChanged;

        // Jab koi cheez actually interact ho jaye (sound, VFX, ya quest isko sunega)
        public static event Action<IInteractable, GameObject> OnInteractableUsed;

        // Jab inventory mein kuch add ya remove ho
        public static event Action<string, int> OnItemChanged;

        // Jab wallet ka balance change ho
        public static event Action<int> OnCurrencyChanged;

        public static void RaiseInteractionTargetChanged(IInteractable target)
        {
            OnInteractionTargetChanged?.Invoke(target);
        }

        public static void RaiseInteractableUsed(IInteractable target, GameObject interactor)
        {
            OnInteractableUsed?.Invoke(target, interactor);
        }

        public static void RaiseItemChanged(string itemId, int newQuantity)
        {
            OnItemChanged?.Invoke(itemId, newQuantity);
        }

        public static void RaiseCurrencyChanged(int newBalance)
        {
            OnCurrencyChanged?.Invoke(newBalance);
        }

        // Play mode restart hone par purane static listeners saaf karne ke liye
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ClearAllListeners()
        {
            OnInteractionTargetChanged = null;
            OnInteractableUsed = null;
            OnItemChanged = null;
            OnCurrencyChanged = null;
        }
    }
}