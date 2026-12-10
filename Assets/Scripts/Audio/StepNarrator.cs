using UnityEngine;
using RoboticArmAR.Data;
using RoboticArmAR.Core;

namespace RoboticArmAR.Audio
{
    /// <summary>
    /// Plays the per-step narration clip. Attach to a spatial AudioSource
    /// parented near the AR content so audio localizes correctly in the
    /// Quest 3 headset.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class StepNarrator : MonoBehaviour
    {
        [SerializeField] private TutorialManager tutorialManager;
        [SerializeField] private bool autoPlayOnStepChange = true;

        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _audioSource.spatialBlend = 1f; // full 3D spatialization for headset
        }

        private void OnEnable()
        {
            if (tutorialManager == null) tutorialManager = TutorialManager.Instance;
            tutorialManager.OnStepChanged.AddListener(OnStepChanged);
        }

        private void OnDisable()
        {
            if (tutorialManager != null)
                tutorialManager.OnStepChanged.RemoveListener(OnStepChanged);
        }

        private void OnStepChanged(AssemblyStepData step)
        {
            _audioSource.Stop();
            if (step.narrationClip == null) return;

            _audioSource.clip = step.narrationClip;
            if (autoPlayOnStepChange)
                _audioSource.Play();
        }

        public void PlayCurrentNarration() => _audioSource.Play();
        public void StopNarration() => _audioSource.Stop();
    }
}
