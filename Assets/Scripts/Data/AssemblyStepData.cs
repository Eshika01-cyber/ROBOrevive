using UnityEngine;

namespace RoboticArmAR.Data
{
    /// <summary>
    /// One step in the OmaElectronics 6-DOF robotic arm assembly sequence.
    /// Create one asset per step via: Assets > Create > RoboticArmAR > Assembly Step
    /// </summary>
    [CreateAssetMenu(fileName = "Step_", menuName = "RoboticArmAR/Assembly Step", order = 0)]
    public class AssemblyStepData : ScriptableObject
    {
        [Header("Identification")]
        public int stepIndex;
        public string stepTitle;

        [TextArea(3, 8)]
        public string instructionText;

    
        // J1..J6 correspond to the 6 axes of the robotic arm (base yaw, shoulder,
        // elbow, wrist roll/pitch/yaw). Update the enum to match OmaElectronics' BOM.
        public enum JointId { Base_J1, Shoulder_J2, Elbow_J3, WristRoll_J4, WristPitch_J5, WristYaw_J6, EndEffector }
        [Header("Which physical joint / part this step covers")]
        public JointId targetJoint;

        [Header("Digital twin references")]
        [Tooltip("Prefab of the part as it should look/attach for this step, parented under the anchored Model Target at runtime")]
        public GameObject partPrefab;
        [Header("Ghost")]
        public GameObject ghostPrefab;

        [Tooltip("Local pose the part animates FROM (e.g. floating beside the arm, exploded view)")]
        public Vector3 explodedLocalPosition;
        public Vector3 explodedLocalEulerAngles;

        [Tooltip("Local pose the part animates TO (its final assembled position)")]
        public Vector3 assembledLocalPosition;
        public Vector3 assembledLocalEulerAngles;

        [Header("Fasteners / tools called out in this step")]
        public string[] requiredTools;
        public string[] requiredFasteners;

        [Header("Media")]
        public AudioClip narrationClip;
        public Sprite referenceDiagram;

        [Header("Validation")]
        [Tooltip("Seconds the user must hold the model target steady + part visually aligned before auto-advancing. 0 = manual Next button only.")]
        public float autoAdvanceHoldTime = 0f;
    }
}
