using UnityEngine;

namespace RoboticArmAR.Data
{
    [CreateAssetMenu(fileName = "TutorialDatabase", menuName = "RoboticArmAR/Tutorial Database")]
    public class TutorialDatabase : ScriptableObject
    {
        public AssemblyStepData[] steps;
    }
}