using System.Collections;
using UnityEngine;

namespace Scentra.PanelesVR.Feedback
{
    public sealed class VisualIndicatorSystem : MonoBehaviour
    {
        [SerializeField] private Renderer[] indicatorRenderers;
        [SerializeField] private Light indicatorLight;
        [SerializeField] private float pulseIntervalSeconds = 0.18f;

        private Coroutine _pulseRoutine;

        public void Show(FeedbackMessage feedback)
        {
            if (_pulseRoutine != null)
                StopCoroutine(_pulseRoutine);

            _pulseRoutine = StartCoroutine(Pulse(feedback));
        }

        private IEnumerator Pulse(FeedbackMessage feedback)
        {
            SetVisible(feedback.IndicatorColor, true);
            yield return new WaitForSeconds(Mathf.Min(feedback.DurationSeconds, pulseIntervalSeconds));
            SetVisible(feedback.IndicatorColor, false);
            _pulseRoutine = null;
        }

        private void SetVisible(Color color, bool visible)
        {
            foreach (var target in indicatorRenderers)
            {
                if (target == null || target.material == null)
                    continue;

                target.material.color = visible ? color : Color.white;
            }

            if (indicatorLight != null)
            {
                indicatorLight.color = color;
                indicatorLight.enabled = visible;
            }
        }
    }
}
