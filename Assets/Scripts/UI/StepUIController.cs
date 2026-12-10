using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RoboticArmAR.Data;
using RoboticArmAR.Core;

namespace RoboticArmAR.UI
{
    public class StepUIController : MonoBehaviour
    {
        [SerializeField] private TMP_Text instructionText;
        [SerializeField] private Button nextButton;
        [SerializeField] private TutorialManager tutorialManager;
        private void Start()
        {
            instructionText.text = "HELLO QUEST";
        }
        private void OnEnable()
        {
            if (tutorialManager == null)
                tutorialManager = TutorialManager.Instance;

            tutorialManager.OnStepChanged.AddListener(RefreshStepUI);

            nextButton.onClick.AddListener(tutorialManager.NextStep);
        }

        private void OnDisable()
        {
            if (tutorialManager == null) return;

            tutorialManager.OnStepChanged.RemoveListener(RefreshStepUI);
            nextButton.onClick.RemoveListener(tutorialManager.NextStep);
        }

        private void RefreshStepUI(AssemblyStepData step)
        {
            if (step == null) return;

            instructionText.text =
                $"Step {step.stepIndex + 1}\n\n{step.instructionText}";
        }
    }
}