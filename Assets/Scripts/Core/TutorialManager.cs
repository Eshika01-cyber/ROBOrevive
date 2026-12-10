using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using RoboticArmAR.Data;
using RoboticArmAR.Animation;

namespace RoboticArmAR.Core
{
    /// <summary>
    /// Central controller for the AR assembly tutorial.
    /// Listens to the Vuforia Model Target anchor for the printed part currently
    /// in view, spawns/animates the correct step prefab under it, and exposes
    /// events the UI / audio / Quest input layers subscribe to.
    /// </summary>
    public class TutorialManager : MonoBehaviour
    {
        public static TutorialManager Instance { get; private set; }

        [Header("Tutorial Database")]
        [SerializeField] private TutorialDatabase tutorialDatabase;

        [Header("Runtime anchor (set automatically by ModelTargetEventHandler)")]
        [SerializeField] private Transform contentAnchor;

        [Header("Events")]
        public UnityEvent<AssemblyStepData> OnStepChanged;
        public UnityEvent<int, int> OnProgressChanged;
        public UnityEvent OnTutorialComplete;

        private int _currentStepIndex = -1;
        private GameObject _currentStepInstance;
        private GameObject _currentGhostInstance;
        private PartAssemblyAnimator _currentAnimator;

        private Coroutine _autoAdvanceRoutine;

        public AssemblyStepData CurrentStep =>
            (tutorialDatabase != null &&
             tutorialDatabase.steps != null &&
             _currentStepIndex >= 0 &&
             _currentStepIndex < tutorialDatabase.steps.Length)
                ? tutorialDatabase.steps[_currentStepIndex]
                : null;

        public int StepCount =>
            tutorialDatabase != null && tutorialDatabase.steps != null
                ? tutorialDatabase.steps.Length
                : 0;

        public int CurrentIndex => _currentStepIndex;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        /// <summary>
        /// Called by ModelTargetEventHandler once the printed model has a stable pose.
        /// </summary>
        public void SetContentAnchor(Transform anchor, int startStep)
        {
            contentAnchor = anchor;

            if (tutorialDatabase != null &&
                tutorialDatabase.steps != null &&
                tutorialDatabase.steps.Length > 0)
            {
                GoToStep(startStep);
            }
            else
            {
                RebuildCurrentStepVisual();
            }
        }

        /// <summary>
        /// Called by ModelTargetEventHandler when tracking is lost.
        /// </summary>
        public void ClearContentAnchor()
        {
            if (_currentStepInstance != null)
                _currentStepInstance.SetActive(false);

            StopAutoAdvance();
        }

        public void GoToStep(int index)
        {
            if (tutorialDatabase == null ||
                tutorialDatabase.steps == null ||
                index < 0 ||
                index >= tutorialDatabase.steps.Length)
                return;

            _currentStepIndex = index;

            RebuildCurrentStepVisual();

            OnStepChanged?.Invoke(CurrentStep);
            OnProgressChanged?.Invoke(_currentStepIndex, tutorialDatabase.steps.Length);

            if (CurrentStep != null && CurrentStep.autoAdvanceHoldTime > 0f)
            {
                StartAutoAdvance(CurrentStep.autoAdvanceHoldTime);
            }
        }

        public void NextStep()
        {
            if (tutorialDatabase == null || tutorialDatabase.steps == null)
                return;

            if (_currentStepIndex + 1 >= tutorialDatabase.steps.Length)
            {
                OnTutorialComplete?.Invoke();
                return;
            }

            int nextStep = _currentStepIndex + 1;

            GoToStep(nextStep);

            StageManager.Instance?.AdvanceToStage(nextStep);
        }

        public void PreviousStep()
        {
            GoToStep(Mathf.Max(0, _currentStepIndex - 1));
        }

        public void RestartTutorial()
        {
            GoToStep(0);
        }

        /// <summary>
        /// Replay the exploded-to-assembled animation for the current step.
        /// </summary>
        public void ReplayCurrentStepAnimation()
        {
            if (_currentAnimator != null)
                _currentAnimator.PlayFromExploded();
        }

        private void RebuildCurrentStepVisual()
        {
            Debug.Log("RebuildCurrentStepVisual Called");

            if (contentAnchor == null)
            {
                Debug.Log("Content Anchor is NULL");
                return;
            }

            if (CurrentStep == null)
            {
                Debug.Log("Current Step is NULL");
                return;
            }

            Debug.Log("Current Step : " + CurrentStep.stepTitle);

            if (_currentGhostInstance != null)
                Destroy(_currentGhostInstance);

            if (CurrentStep.ghostPrefab != null)
            {
                Debug.Log("Instantiating Ghost : " + CurrentStep.ghostPrefab.name);

                _currentGhostInstance =
                    Instantiate(CurrentStep.ghostPrefab, contentAnchor);

                _currentGhostInstance.transform.localPosition =
                    CurrentStep.assembledLocalPosition;

                _currentGhostInstance.transform.localEulerAngles =
                    CurrentStep.assembledLocalEulerAngles;
            }
            else
            {
                Debug.Log("Ghost Prefab is NULL");
            }
        }
        private void StartAutoAdvance(float holdSeconds)
        {
            StopAutoAdvance();
            _autoAdvanceRoutine = StartCoroutine(AutoAdvanceRoutine(holdSeconds));
        }

        private void StopAutoAdvance()
        {
            if (_autoAdvanceRoutine != null)
            {
                StopCoroutine(_autoAdvanceRoutine);
                _autoAdvanceRoutine = null;
            }
        }

        private IEnumerator AutoAdvanceRoutine(float holdSeconds)
        {
            yield return new WaitForSeconds(holdSeconds);
            NextStep();
        }
    }
}