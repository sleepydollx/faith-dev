using TMPro;
using UnityEngine;
using FaithSerene.Player;
using FaithSerene.World;

namespace FaithSerene.UI
{
    public class InteractionPromptUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInteractor playerInteractor;
        [SerializeField] private GameObject promptContainer;
        [SerializeField] private TMP_Text promptLabel;

        [Header("Display")]
        [SerializeField] private string keyHint = "E";

        private IInteractable activeTarget;

        private void Awake()
        {
            HidePrompt();
        }

        private void OnEnable()
        {
            if (playerInteractor != null)
            {
                playerInteractor.OnTargetChanged += HandleTargetChanged;
            }
        }

        private void OnDisable()
        {
            if (playerInteractor != null)
            {
                playerInteractor.OnTargetChanged -= HandleTargetChanged;
            }
        }

        private void Update()
        {
            if (activeTarget == null) return;

            if (!activeTarget.CanInteract && promptContainer.activeSelf)
            {
                HidePrompt();
            }
            else if (activeTarget.CanInteract && !promptContainer.activeSelf)
            {
                ShowPrompt(activeTarget.InteractionPrompt);
            }
        }

        private void HandleTargetChanged(IInteractable newTarget)
        {
            activeTarget = newTarget;

            if (activeTarget != null && activeTarget.CanInteract)
            {
                ShowPrompt(activeTarget.InteractionPrompt);
            }
            else
            {
                HidePrompt();
            }
        }

        private void ShowPrompt(string actionText)
        {
            if (promptLabel != null)
            {
                promptLabel.text = $"[{keyHint}] {actionText}";
            }

            if (promptContainer != null)
            {
                promptContainer.SetActive(true);
            }
        }

        private void HidePrompt()
        {
            if (promptContainer != null)
            {
                promptContainer.SetActive(false);
            }
        }
    }
}