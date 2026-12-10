using UnityEngine;
using Vuforia;

public class PartTargetEventHandler : MonoBehaviour
{
    [Header("Part Number")]
    [SerializeField] private int partNumber;

    [Header("Virtual Model")]
    [SerializeField] private GameObject virtualModel;

    private ObserverBehaviour observer;
    private bool detected = false;

    private void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();

        if (observer == null)
        {
            Debug.LogError(
                "PartTargetEventHandler: ObserverBehaviour missing on " +
                gameObject.name
            );
        }

        // Hide virtual model until the physical part is detected.
        if (virtualModel != null)
        {
            virtualModel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (observer != null)
        {
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
        }

        detected = false;

        if (virtualModel != null)
        {
            virtualModel.SetActive(false);
        }
    }

    private void OnDisable()
    {
        if (observer != null)
        {
            observer.OnTargetStatusChanged -= OnTargetStatusChanged;
        }

        detected = false;

        if (virtualModel != null)
        {
            virtualModel.SetActive(false);
        }

        if (PartDetectionManager.Instance != null)
        {
            PartDetectionManager.Instance.PartLost(partNumber);
        }
    }

    private void OnTargetStatusChanged(
        ObserverBehaviour behaviour,
        TargetStatus status)
    {
        // IMPORTANT:
        // Only TRACKED means the physical Model Target
        // is currently being visually tracked.
        //
        // We deliberately DO NOT use EXTENDED_TRACKED here.
        bool isTracked =
            status.Status == Status.TRACKED;

        // =====================================================
        // PART DETECTED
        // =====================================================

        if (isTracked)
        {
            if (!detected)
            {
                detected = true;

                Debug.Log(
                    "========== PART DETECTED =========="
                );

                Debug.Log(
                    "Part " + partNumber +
                    " Detected : " +
                    behaviour.TargetName
                );

                // ---------------------------------------------
                // SHOW VIRTUAL MODEL
                // ---------------------------------------------

                if (virtualModel != null)
                {
                    virtualModel.SetActive(true);

                    Debug.Log(
                        "Virtual Model ENABLED : " +
                        virtualModel.name
                    );
                }
                else
                {
                    Debug.LogError(
                        "Virtual Model is NOT assigned for Part " +
                        partNumber
                    );
                }

                // ---------------------------------------------
                // SHOW JARVIS UI
                // ---------------------------------------------

                if (PartDetectionManager.Instance != null)
                {
                    PartDetectionManager.Instance.PartDetected(
                        partNumber
                    );
                }
                else
                {
                    Debug.LogError(
                        "PartDetectionManager.Instance IS NULL"
                    );
                }

                Debug.Log(
                    "==================================="
                );
            }
        }

        // =====================================================
        // PART NO LONGER VISUALLY TRACKED
        // =====================================================

        else
        {
            if (detected)
            {
                detected = false;

                Debug.Log(
                    "========== PART TRACKING LOST =========="
                );

                Debug.Log(
                    "Part " + partNumber +
                    " is no longer visually tracked."
                );

                // ---------------------------------------------
                // HIDE VIRTUAL MODEL
                // ---------------------------------------------

                if (virtualModel != null)
                {
                    virtualModel.SetActive(false);

                    Debug.Log(
                        "Virtual Model DISABLED : " +
                        virtualModel.name
                    );
                }

                // ---------------------------------------------
                // HIDE JARVIS UI
                // ---------------------------------------------

                if (PartDetectionManager.Instance != null)
                {
                    PartDetectionManager.Instance.PartLost(
                        partNumber
                    );
                }

                Debug.Log(
                    "========================================"
                );
            }
        }
    }
}