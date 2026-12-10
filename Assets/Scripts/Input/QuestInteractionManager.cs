using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace RoboticArmAR.InputHandling
{
    /// <summary>
    /// Thin wrapper around Unity's XR Interaction Toolkit (used together with
    /// the Meta XR SDK / OpenXR Meta feature group) so the tutorial reacts to
    /// Quest 3 controllers AND hand tracking without extra per-scene wiring.
    ///
    /// Setup in Unity 6.5:
    /// 1. Window > Package Manager > install "XR Interaction Toolkit" and
    ///    "Meta XR All-in-One SDK" (or OpenXR Meta feature group).
    /// 2. Project Settings > XR Plug-in Management > enable OpenXR, tick
    ///    "Meta Quest Support" feature group, enable Hand Tracking Subsystem.
    /// 3. Set Player Settings > Android > Minimum API to match Quest 3 reqs,
    ///    switch build target to Android.
    /// 4. Add an XR Origin (VR) with passthrough enabled (Meta XR: OVRPassthroughLayer
    ///    or OpenXR "App Space Warp"/environment blend mode Alpha Blend) so the
    ///    printed robotic arm parts remain visible through the headset cameras.
    /// 5. Add Ray Interactors on each controller + a Poke Interactor for direct
    ///    hand-tracking taps on the world-space UI buttons.
    /// </summary>
    public class QuestInteractionManager : MonoBehaviour
    {
        [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor leftRayInteractor;
        [SerializeField] private UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor rightRayInteractor;

        [Header("Controller shortcuts (optional, in addition to UI taps)")]
        [SerializeField] private InputHelpers.Button nextStepButton = InputHelpers.Button.PrimaryButton;
        [SerializeField] private InputHelpers.Button prevStepButton = InputHelpers.Button.SecondaryButton;

        private void Update()
        {
            HandleControllerShortcut(UnityEngine.XR.XRNode.RightHand, nextStepButton, () =>
                Core.TutorialManager.Instance?.NextStep());

            HandleControllerShortcut(UnityEngine.XR.XRNode.LeftHand, prevStepButton, () =>
                Core.TutorialManager.Instance?.PreviousStep());
        }

        private bool _nextWasPressed;
        private bool _prevWasPressed;

        private void HandleControllerShortcut(UnityEngine.XR.XRNode node, InputHelpers.Button button, System.Action onPressed)
        {
            var devices = new System.Collections.Generic.List<UnityEngine.XR.InputDevice>();
            UnityEngine.XR.InputDevices.GetDevicesAtXRNode(node, devices);
            if (devices.Count == 0) return;

            bool isPressed = InputHelpers.IsPressed(devices[0], button, out bool pressed) && pressed;

            bool wasPressed = node == UnityEngine.XR.XRNode.RightHand ? _nextWasPressed : _prevWasPressed;
            if (isPressed && !wasPressed)
                onPressed?.Invoke();

            if (node == UnityEngine.XR.XRNode.RightHand) _nextWasPressed = isPressed;
            else _prevWasPressed = isPressed;
        }
    }
}
