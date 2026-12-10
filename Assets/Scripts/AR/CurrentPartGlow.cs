using UnityEngine;

public class CurrentPartGlow : MonoBehaviour
{
    [Header("Glow Settings")]
    [SerializeField] private float minIntensity = 1.5f;
    [SerializeField] private float maxIntensity = 4f;
    [SerializeField] private float speed = 2f;

    private Material material;
    private Color baseEmission;

    private void Awake()
    {
        Renderer renderer = GetComponent<Renderer>();

        if (renderer == null)
        {
            Debug.LogWarning(
                "CurrentPartGlow: No Renderer found on " +
                gameObject.name
            );
            enabled = false;
            return;
        }

        // Create an instance so we don't modify the
        // shared material used by other parts.
        material = renderer.material;

        if (material.HasProperty("_EmissionColor"))
        {
            baseEmission =
                material.GetColor("_EmissionColor");
        }
        else
        {
            Debug.LogWarning(
                "CurrentPartGlow: Material has no EmissionColor."
            );

            enabled = false;
        }
    }

    private void Update()
    {
        float pulse =
            Mathf.Lerp(
                minIntensity,
                maxIntensity,
                (Mathf.Sin(Time.time * speed) + 1f) * 0.5f
            );

        material.SetColor(
            "_EmissionColor",
            baseEmission * pulse
        );
    }
}