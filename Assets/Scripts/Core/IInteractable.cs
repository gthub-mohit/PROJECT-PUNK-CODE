using UnityEngine;

namespace Game.Core
{
    // Jab player kisi cheez ke saath interact karta hai, toh ye packet saath jata hai
    // taaki door/chest ko pata ho ki interact kisne kiya (player ka GameObject, etc.)
    public struct InteractionContext
    {
        public GameObject Interactor;
        public Vector3 HitPoint;

        public InteractionContext(GameObject interactor, Vector3 hitPoint)
        {
            Interactor = interactor;
            HitPoint = hitPoint;
        }
    }

    // Sabhi interact hone wali cheezon (Door, Chest, Cube, NPC) ke liye common rule.
    // Isse E button ko jaanne ki zarurat nahi ki samne kya rakha hai—wo bas Interact() call karega.
    public interface IInteractable
    {
        // Screen par crosshair ke neeche jo text dikhega (e.g. "Open Door", "Pick Up Cube")
        string PromptText { get; }

        // Kya abhi player isse interact kar sakta hai? (e.g. door locked hai ya busy hai)
        bool CanInteract(InteractionContext context);

        // Asli kaam jo E dabane par hoga
        void Interact(InteractionContext context);
    }
}