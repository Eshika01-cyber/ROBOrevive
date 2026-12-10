using UnityEngine;
using Vuforia;
using RoboticArmAR.Core;

namespace RoboticArmAR.AR
{
    [RequireComponent(typeof(ObserverBehaviour))]
    public class ModelTargetEventHandler : MonoBehaviour
    {
        [SerializeField] private Transform contentRoot;

        [Header("Tutorial Settings")]
        [SerializeField] private int startingStepIndex = 0;

        [Header("UI")]
        [SerializeField] private GameObject trackingLostHint;

        private ObserverBehaviour _observerBehaviour;
        private bool _wasTracked = false;

        private void Awake()
        {
            _observerBehaviour = GetComponent<ObserverBehaviour>();

            if (contentRoot == null)
                contentRoot = transform;
        }

        private void OnEnable()
        {
            if (_observerBehaviour != null)
                _observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }

        private void OnDisable()
        {
            if (_observerBehaviour != null)
                _observerBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }

        private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
        {
            bool isTracked =
                status.Status == Status.TRACKED ||
                status.Status == Status.EXTENDED_TRACKED;

            if (!isTracked)
            {
                

                if (trackingLostHint != null)
                    trackingLostHint.SetActive(true);

                return;
            }

          

            Debug.Log("MODEL TARGET FOUND : " + behaviour.TargetName);

            if (trackingLostHint != null)
                trackingLostHint.SetActive(false);

            // Show the correct tutorial step
            TutorialManager.Instance?.SetContentAnchor(contentRoot, startingStepIndex);

          
        }

        public string GetActiveTargetName()
        {
            return _observerBehaviour != null ? _observerBehaviour.TargetName : string.Empty;
        }
    }
}