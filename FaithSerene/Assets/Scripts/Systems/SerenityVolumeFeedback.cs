using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using FaithSerene.Core;

namespace FaithSerene.Systems
{
    public class SerenityVolumeFeedback : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SerenityController serenityController;
        [SerializeField] private Volume postProcessVolume;
        
        [Header("Vignette (Low -> High Serenity)")]
        [SerializeField] private float depletedVignette = 0.48f;
        [SerializeField] private float fullVignette = 0.15f;

        [Header("Bloom (Low -> High Serenity)")]
        [SerializeField] private float depletedBloom = 0.2f;
        [SerializeField] private float fullBloom = 1.4f;

        [Header("Saturation (Low -> High Serenity)")]
        [SerializeField] private float depletedSaturation = -65f;
        [SerializeField] private float fullSaturation = 0f;

        [Header("Smoothing")]
        [SerializeField] private float transitionSpeed = 3f;

        private Vignette vignette;
        private Bloom bloom;
        private ColorAdjustments colorAdjustments;

        private float targetNormalized = 1f;
        private float currentNormalized = 1f;

        private void Awake()
        {
            if (postProcessVolume != null && postProcessVolume.profile != null)
            {
                postProcessVolume.profile.TryGet(out vignette);
                postProcessVolume.profile.TryGet(out bloom);
                postProcessVolume.profile.TryGet(out colorAdjustments);
            }
        }

        private void OnEnable()
        {
            if (serenityController != null)
            {
                serenityController.OnSerenityChanged += HandleSerenityChanged;
            }
        }

        private void OnDisable()
        {
            if (serenityController != null)
            {
                serenityController.OnSerenityChanged -= HandleSerenityChanged;
            }
        }

        private void Start()
        {
            if (serenityController != null)
            {
                targetNormalized = serenityController.NormalizedSerenity;
                currentNormalized = targetNormalized;
                ApplyVisuals(currentNormalized);
            }
        }

        private void Update()
        {
            if (Mathf.Approximately(currentNormalized, targetNormalized)) return;

            currentNormalized = Mathf.MoveTowards(
                currentNormalized,
                targetNormalized,
                transitionSpeed * Time.deltaTime
            );

            ApplyVisuals(currentNormalized);
        }

        private void HandleSerenityChanged(float normalizedValue)
        {
            targetNormalized = normalizedValue;
        }

        private void ApplyVisuals(float t)
        {
            if (vignette != null)
            {
                vignette.intensity.value = Mathf.Lerp(depletedVignette, fullVignette, t);
            }

            if (bloom != null)
            {
                bloom.intensity.value = Mathf.Lerp(depletedBloom, fullBloom, t);
            }

            if (colorAdjustments != null)
            {
                colorAdjustments.saturation.value = Mathf.Lerp(depletedSaturation, fullSaturation, t);
            }
        }
    }
}