using UnityEngine;

public class StartupTest : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("STARTUP TEST - AWAKE");
    }

    private void Start()
    {
        Debug.Log("STARTUP TEST - START");
    }
}