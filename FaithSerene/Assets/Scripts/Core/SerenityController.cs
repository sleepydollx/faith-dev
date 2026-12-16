using System;
using UnityEngine;

namespace FaithSerene.Core
{
    public class SerenityController : MonoBehaviour
    {
        [Header("Serenity Settings")]
        [SerializeField] private float maxSerenity = 100f;
        [SerializeField] private float startingSerenity = 100f;
        [SerializeField] private float passiveChangeRate = 0f;

        public float CurrentSerenity { get; private set; }
        public float NormalizedSerenity => maxSerenity > 0f ? CurrentSerenity / maxSerenity : 0f;

        public event Action<float> OnSerenityChanged;
        public event Action OnSerenityDepleted;
        public event Action OnSerenityRestored;

        private bool isDepleted;

        private void Awake()
        {
            CurrentSerenity = Mathf.Clamp(startingSerenity, 0f, maxSerenity);
        }

        private void Start()
        {
            OnSerenityChanged?.Invoke(NormalizedSerenity);
        }

        private void Update()
        {
            if (Mathf.Approximately(passiveChangeRate, 0f)) return;
            ModifySerenity(passiveChangeRate * Time.deltaTime);
        }

        public void ModifySerenity(float amount)
        {
            if (Mathf.Approximately(amount, 0f)) return;

            float previous = CurrentSerenity;
            CurrentSerenity = Mathf.Clamp(CurrentSerenity + amount, 0f, maxSerenity);

            if (Mathf.Approximately(previous, CurrentSerenity)) return;

            OnSerenityChanged?.Invoke(NormalizedSerenity);

            if (CurrentSerenity <= 0f && !isDepleted)
            {
                isDepleted = true;
                OnSerenityDepleted?.Invoke();
            }
            else if (CurrentSerenity > 0f && isDepleted)
            {
                isDepleted = false;
                OnSerenityRestored?.Invoke();
            }
        }

        public void SetPassiveRate(float newRate)
        {
            passiveChangeRate = newRate;
        }
    }
}