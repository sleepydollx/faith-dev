using System;
using UnityEngine;
using FaithSerene.Core;

namespace FaithSerene.Entity
{
    public class DissonanceEntity : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform playerTransform;
        [SerializeField] private SerenityController targetSerenity;

        [Header("Presence Settings")]
        [SerializeField] private float influenceRadius = 8f;
        [SerializeField] private float maxDrainPerSecond = 12f;
        [SerializeField] private bool requireLineOfSight = true;
        [SerializeField] private LayerMask occlusionMask;
        [SerializeField] private Vector3 eyeOffset = new Vector3(0f, 1.4f, 0f);

        public event Action OnPresenceEntered;
        public event Action OnPresenceExited;

        public bool IsAffectingPlayer { get; private set; }

        private void Awake()
        {
            if (targetSerenity == null && playerTransform != null)
            {
                playerTransform.TryGetComponent(out targetSerenity);
            }
        }

        private void Update()
        {
            if (playerTransform == null || targetSerenity == null) return;

            Vector3 origin = transform.position + eyeOffset;
            Vector3 targetPos = playerTransform.position + eyeOffset;
            float distance = Vector3.Distance(origin, targetPos);

            bool withinRange = distance <= influenceRadius;
            bool hasSight = !requireLineOfSight || !Physics.Linecast(origin, targetPos, occlusionMask);
            bool shouldAffect = withinRange && hasSight;

            UpdatePresenceState(shouldAffect);

            if (!shouldAffect) return;

            float proximityFactor = 1f - Mathf.Clamp01(distance / influenceRadius);
            float drainAmount = maxDrainPerSecond * proximityFactor * Time.deltaTime;
            targetSerenity.ModifySerenity(-drainAmount);
        }

        private void UpdatePresenceState(bool currentState)
        {
            if (currentState == IsAffectingPlayer) return;

            IsAffectingPlayer = currentState;

            if (IsAffectingPlayer)
            {
                OnPresenceEntered?.Invoke();
            }
            else
            {
                OnPresenceExited?.Invoke();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.85f, 0.85f, 0.95f, 0.35f);
            Gizmos.DrawWireSphere(transform.position + eyeOffset, influenceRadius);
        }
    }
}