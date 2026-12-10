using UnityEngine;
using Oculus.Voice;
using Meta.WitAi.Json;

public class VoiceResponseDebugger : MonoBehaviour
{
    [SerializeField] private AppVoiceExperience voice;

    private void Awake()
    {
        if (voice == null)
            voice = GetComponent<AppVoiceExperience>();
    }

    private void Start()
    {
        Debug.Log("VOICE READY");

        if (voice != null)
            voice.Activate();
    }

    public void OnResponse(WitResponseNode response)
    {
        Debug.Log(response.ToString());

        string text = response["text"].Value.ToLower();

        Debug.Log("Recognized: " + text);

        VoiceCommandHandler handler = FindFirstObjectByType<VoiceCommandHandler>();

        if (handler == null)
        {
            Debug.LogError("VoiceCommandHandler not found!");
            return;
        }

        if (text.Contains("next"))
            handler.NextStep();

        else if (text.Contains("previous") || text.Contains("back"))
            handler.PreviousStep();

        else if (text.Contains("restart"))
            handler.RestartTutorial();

        if (voice != null)
            voice.Activate();
    }
}