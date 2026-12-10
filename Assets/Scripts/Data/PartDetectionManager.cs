using UnityEngine;
using TMPro;
using RoboticArmAR.Core;

public class PartDetectionManager : MonoBehaviour
{
    public static PartDetectionManager Instance;

    [Header("Part Targets -- index 0 = Part 1, index 1 = Part 2, etc.")]
    [Tooltip("Assign each loose-part Model Target GameObject here, in order.")]
    public GameObject[] partTargets;

    [Header("JARVIS Detection UI")]
    [SerializeField] private GameObject detectionHUD;
    [SerializeField] private TextMeshProUGUI statusText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        DisableAllParts();

        // HUD hidden until Part 1 is actually detected.
        if (detectionHUD != null)
        {
            detectionHUD.SetActive(false);
        }

        if (statusText != null)
        {
            statusText.text = "";
        }
    }

    public void ActivatePart(int partNumber)
    {
        Debug.LogError("===== ACTIVATE PART START =====");
        Debug.LogError("Requested Part = " + partNumber);

        // Stop StageManager from interfering with the part target.
        StageManager.Instance?.PauseCycling();

        // Turn OFF all loose-part targets.
        DisableAllParts();

        // Hide previous detection UI.
        HideDetectionUI();

        int index = partNumber - 1;

        Debug.LogError("Calculated Array Index = " + index);

        if (partTargets == null)
        {
            Debug.LogError("ERROR: partTargets ARRAY IS NULL");
            return;
        }

        Debug.LogError("partTargets Length = " + partTargets.Length);

        if (index < 0 || index >= partTargets.Length)
        {
            Debug.LogError("ERROR: INDEX OUT OF RANGE");
            return;
        }

        if (partTargets[index] == null)
        {
            Debug.LogError(
                "ERROR: Part target at index " +
                index +
                " IS NULL"
            );

            return;
        }

        GameObject selectedTarget = partTargets[index];

        Debug.LogError(
            "Selected Target = " +
            selectedTarget.name
        );

        selectedTarget.SetActive(true);

        Debug.LogError(
            "Target Active After SetActive = " +
            selectedTarget.activeSelf
        );

        Debug.LogError("===== ACTIVATE PART END =====");
    }

    // =====================================================
    // CALLED WHEN VUFORIA ACTUALLY DETECTS THE PART
    // =====================================================

    public void PartDetected(int partNumber)
    {
        Debug.LogError(
            "===== PART DETECTION UI ====="
        );

        Debug.LogError(
            "PART " +
            partNumber +
            " DETECTED"
        );

        // Show HUD.
        if (detectionHUD != null)
        {
            detectionHUD.SetActive(true);

            Debug.LogError(
                "Detection HUD ENABLED"
            );
        }
        else
        {
            Debug.LogError(
                "Detection HUD IS NOT ASSIGNED"
            );
        }

        // Set the exact message.
        if (statusText != null)
        {
            statusText.text =
                "✓ Part " +
                partNumber +
                " Detected";

            Debug.LogError(
                "STATUS TEXT = " +
                statusText.text
            );
        }
        else
        {
            Debug.LogError(
                "StatusText IS NOT ASSIGNED"
            );
        }

        Debug.LogError(
            "============================="
        );
    }

    // =====================================================
    // CALLED WHEN VUFORIA LOSES THE PART
    // =====================================================

    public void PartLost(int partNumber)
    {
        Debug.LogError(
            "PART " +
            partNumber +
            " TRACKING LOST"
        );

        HideDetectionUI();
    }

    // =====================================================
    // HIDE DETECTION UI
    // =====================================================

    private void HideDetectionUI()
    {
        if (detectionHUD != null)
        {
            detectionHUD.SetActive(false);
        }

        if (statusText != null)
        {
            statusText.text = "";
        }
    }

    // =====================================================
    // EXIT PART IDENTIFICATION MODE
    // =====================================================

    public void ExitPartIdentificationMode()
    {
        DisableAllParts();

        HideDetectionUI();

        StageManager.Instance?.ResumeCycling();
    }

    // =====================================================
    // DISABLE ALL PART TARGETS
    // =====================================================

    private void DisableAllParts()
    {
        if (partTargets == null)
            return;

        foreach (GameObject target in partTargets)
        {
            if (target != null)
            {
                target.SetActive(false);
            }
        }
    }
}