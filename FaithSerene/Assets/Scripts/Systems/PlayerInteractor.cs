using System;
using UnityEngine;

namespace FaithSerene.Interaction
{
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Raycast Settings")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float interactDistance = 3f;
        [SerializeField] private LayerMask interactableLayer;
        [SerializeField] private KeyCode interactKey = KeyCode.E;

        public event Action<IInteractable> OnTargetChanged;

        private IInteractable currentTarget;

        private void Update()
        {
            ScanForInteractable();

            if (currentTarget != null && currentTarget.CanInteract && Input.GetKeyDown(interactKey))
            {
                currentTarget.Interact(gameObject);
            }
        }

        private void ScanForInteractable()
        {
            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            IInteractable hitInteractable = null;

            if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableLayer))
            {
                hit.collider.TryGetComponent(out hitInteractable);
            }

            if (hitInteractable == currentTarget) return;

            currentTarget = hitInteractable;
            OnTargetChanged?.Invoke(currentTarget);
        }
    }
}