using UnityEngine; 
using FaithSerene.Core;

namespace FaithSerene.Systems
{
    public class AudioFeedback : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SerenityController serenityController;
        [SerializeField] private AudioSource AmbientSource;
        [SerializeField] private AudioSource tensionDroneSource;
        [SerializeField] private AudioLowPassFilter masterLowPass;

        [Header("Volume Settings")]
        [SerializeField] private float maxSereneVolume = 0.6f;
        [SerializeField] private float maxTensionVolume = 0.75f;

        [Header("Low-Pass Cutoff (Hz)")]
        [SerializeField] private float depletedCutoff = 650f;
        [SerializeField] private float fullCutoff = 22000f;

        [Header("Smoothing")]
        [SerializeField] private float transitionSpeed = 2.5f;

        private float targetNormalized = 1f;
        private float currentNormalized = 1f;

        private void OnEnable()
        {
            if (serenityController != null)
            {
                serenityController.OnSerenityChanged += HandleSerenityChanged;
            }
        }

        private void Start()
        {
            if (serenityController != null)
            {
                targetNormalized = serenityController.NormalizedSerenity;
                currentNormalized = targetNormalized;
                ApplyAudio(currentNormalized);
            }
        }

        private void Update()
        {
            if (MathF.Approximately(currentNormalized, targetNormalized)) return;

            currentNormalized = MathF.MoveTowards(
                currentNormalized,
                targetNormalized,
                transitionSpeed * Time.deltaTime
            );

            ApplyAudio(currentNormalized);
        }

        private void HandleSerenityChanged(float normalizedValue)
        {
            targetNormalized = normalizedValue;
        }

        private void ApplyAudio(float t)
        {
            if (AmbientSource != null)
            {
                AmbientSource.volume = MathF.Lerp(0f, maxSereneVolume, t);

            } 

            if (tensionDroneSource != null)
            {
                tensionDroneSource.volume = MathF.Lerp(maxTensionVolume, 0f, t);
            }

            if (masterLowPass != null)
            {
                float curvedT = t * t;
                masterLowPassPass.cutoffFrequency = MathF.Lerp(depletedCutoff, fullCutoffl, curvedT);
            }

        }
    }
}

