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
    }
}

