using System.Collections;
using UnityEngine;

namespace RoboticArmAR.Animation
{
    /// <summary>
    /// Animates a step's part prefab from an "exploded" pose (floating next to
    /// the arm, showing where it goes) to its final assembled local pose.
    /// No external tweening package required.
    /// </summary>
    public class PartAssemblyAnimator : MonoBehaviour
    {
        [SerializeField] private float durationSeconds = 1.2f;
        [SerializeField] private AnimationCurve easeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        private Vector3 _fromPos, _toPos;
        private Vector3 _fromEuler, _toEuler;
        private Coroutine _routine;

        public void Configure(Vector3 fromPos, Vector3 fromEuler, Vector3 toPos, Vector3 toEuler)
        {
            _fromPos = fromPos;
            _fromEuler = fromEuler;
            _toPos = toPos;
            _toEuler = toEuler;
        }

        public void PlayFromExploded()
        {
            if (_routine != null) StopCoroutine(_routine);
            transform.localPosition = _fromPos;
            transform.localEulerAngles = _fromEuler;
            _routine = StartCoroutine(AnimateRoutine());
        }

        /// <summary>Snap immediately to the assembled pose (e.g. when replaying previous steps).</summary>
        public void SnapToAssembled()
        {
            if (_routine != null) StopCoroutine(_routine);
            transform.localPosition = _toPos;
            transform.localEulerAngles = _toEuler;
        }

        private IEnumerator AnimateRoutine()
        {
            float t = 0f;
            while (t < durationSeconds)
            {
                t += Time.deltaTime;
                float eased = easeCurve.Evaluate(Mathf.Clamp01(t / durationSeconds));
                transform.localPosition = Vector3.Lerp(_fromPos, _toPos, eased);
                transform.localEulerAngles = Vector3.Lerp(_fromEuler, _toEuler, eased);
                yield return null;
            }
            transform.localPosition = _toPos;
            transform.localEulerAngles = _toEuler;
        }
    }
}
