using UnityEngine;
using Meta.WitAi.Json;
using Oculus.Voice;
using RoboticArmAR.Core;

public class VoiceCommandHandler : MonoBehaviour
{
    [SerializeField] private AppVoiceExperience voice;

    private void Awake()
    {
        if (voice == null)
            voice = GetComponent<AppVoiceExperience>();
    }

    private void Start()
    {
        // Kick off the very first listen. (Previously this only happened
        // once, in VoiceResponseDebugger.Start(), and was never repeated.)
        TryActivate();
    }

    private void TryActivate()
    {
        // Avoid calling Activate() while a request/listen session is already
        // in progress.
        if (voice != null && !voice.Active)
        {
            voice.Activate();
        }
    }

    public void OnResponse(WitResponseNode response)
    {
        string text = response["text"].Value;

        // Wit.ai can sometimes return a response with no recognized text
        // (e.g. silence, noise). Bail out safely instead of processing junk.
        if (string.IsNullOrWhiteSpace(text))
        {
            voice?.Activate();
            return;
        }

        Debug.Log("VOICE HEARD: " + text);

        text = text.ToLower();

        if (text.Contains("next"))
        {
            NextStep();
        }
        else if (text.Contains("previous") || text.Contains("back"))
        {
            PreviousStep();
        }
        else if (text.Contains("restart"))
        {
            RestartTutorial();
        }
        else if (text.Contains("repeat"))
        {
            TutorialManager.Instance?.ReplayCurrentStepAnimation();
        }

        // Re-arm the mic so the NEXT thing the user says is also heard.
        // NOTE: call Activate() unconditionally here, NOT guarded by
        // voice.Active. The SDK invokes OnResponse() from OnRequestSuccess()
        // *before* it removes the just-finished request from its internal
        // Requests set (that happens later, in OnRequestComplete()). So
        // voice.Active is still (incorrectly) true at this exact point, and
        // a "!voice.Active" guard here would silently block re-activation
        // forever after the very first command.
        voice?.Activate();
    }

    public void NextStep()
    {
        Debug.Log("VOICE: NEXT");
        TutorialManager.Instance?.NextStep();
    }

    public void PreviousStep()
    {
        Debug.Log("VOICE: PREVIOUS");
        TutorialManager.Instance?.PreviousStep();
    }

    public void RestartTutorial()
    {
        Debug.Log("VOICE: RESTART");
        TutorialManager.Instance?.RestartTutorial();
    }
}