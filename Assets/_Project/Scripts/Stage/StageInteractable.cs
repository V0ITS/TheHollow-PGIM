using UnityEngine;

namespace TheHollowBelow.Stage
{
    public abstract class StageInteractable : MonoBehaviour
    {
        public abstract string Prompt { get; }
        public virtual string InputPrompt => "E / Square — " + Prompt;
        public virtual float GetInteractionRadius(float defaultRadius) => defaultRadius;
        public abstract bool IsAvailable { get; }
        public abstract void Interact();
    }
}
