using UnityEngine;

namespace RoboticArmAR.Core
{
    public class StageManager : MonoBehaviour
    {
        public static StageManager Instance;

        [Header("Assign Stage_01 to Stage_14 here")]
        [SerializeField] private GameObject[] stageTargets;

        private int currentStage = 0;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            // Start with Stage 01 enabled
            ActivateStage(0);
        }

        public void ActivateStage(int stageIndex)
        {
            if (stageTargets == null || stageTargets.Length == 0)
                return;

            if (stageIndex < 0 || stageIndex >= stageTargets.Length)
                return;

            currentStage = stageIndex;

            for (int i = 0; i < stageTargets.Length; i++)
            {
                stageTargets[i].SetActive(i == stageIndex);
            }

            Debug.Log("Active Stage : " + (stageIndex + 1));
        }

        public void AdvanceToStage(int stageIndex)
        {
            if (stageTargets == null || stageTargets.Length == 0)
                return;

            if (stageIndex >= stageTargets.Length)
            {
                Debug.Log("Tutorial Complete");
                return;
            }

            ActivateStage(stageIndex);
        }

        public int CurrentStage => currentStage;
    }
}