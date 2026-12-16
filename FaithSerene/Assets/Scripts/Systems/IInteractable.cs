using UnityEngine;
namespace FaithSerene.Interaction
{
    public interface IInteraction
    {
        string InteractionPrompt { get; }
        bool CanInteract { get; }
        void Interact(GameObject interactor);
    }
}