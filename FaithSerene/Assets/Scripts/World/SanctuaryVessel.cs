using System;
using UnityEngine;
using FaithSerene.Core;

namespace FaithSerene.World
{
    public class SanctuaryVessel : MonoBehaviour, IInteractable
    {
        [Header("Interaction")]
        [SerializeField] private string interactionPrompt = "Restore Serenity";
        [SerializeField] private float restoreAmount = 35f;

        [Header("Usage")]
        [SerializeField] private bool oneTimeUse = false;
        [SerializeField] private float cooldownDuration = 10f;

        [Header("Fallback Reference")]
        [SerializeField] private SerenityController fallbackSerenity;

        public event Action OnInteracted;
        public event Action OnReady;

        public string InteractionPrompt => interactionPrompt;
        public bool CanInteract => !isConsumed && !isOnCooldown;

        private bool isConsumed;
        private bool isOnCooldown;
        private float cooldownTimer;

        private void Update()
        {
            if (!isOnCooldown) return;

            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                isOnCooldown = false;
                cooldownTimer = 0f;
                OnReady?.Invoke();
            }
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract) return;

            SerenityController target = null;
            if (interactor != null)
            {
                target = interactor.GetComponentInParent<SerenityController>();
            }

            if (target == null)
            {
                target = fallbackSerenity;
            }

            if (target == null) return;

            target.ModifySerenity(restoreAmount);
            OnInteracted?.Invoke();

            if (oneTimeUse)
            {
                isConsumed = true;
            }
            else if (cooldownDuration > 0f)
            {
                isOnCooldown = true;
                cooldownTimer = cooldownDuration;
            }
        }
    }
}