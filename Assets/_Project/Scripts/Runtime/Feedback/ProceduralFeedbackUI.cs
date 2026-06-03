using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Scentra.PanelesVR.Feedback
{
    public sealed class ProceduralFeedbackUI : MonoBehaviour
    {
        [SerializeField] private Text messageText;
        [SerializeField] private Canvas canvas;
        [SerializeField] private Vector3 localOffset = new(0f, 1.55f, 1.35f);

        private Coroutine _hideRoutine;

        private void Awake()
        {
            EnsureWorldSpaceUi();
        }

        public void Show(FeedbackMessage feedback)
        {
            if (messageText == null)
                return;

            messageText.text = feedback.LearnerMessage;
            messageText.color = feedback.IndicatorColor;
            if (canvas != null)
                canvas.enabled = true;

            if (_hideRoutine != null)
                StopCoroutine(_hideRoutine);
            _hideRoutine = StartCoroutine(HideAfter(feedback.DurationSeconds));
        }

        private IEnumerator HideAfter(float delay)
        {
            yield return new WaitForSeconds(delay);
            if (canvas != null)
                canvas.enabled = false;
        }

        private void EnsureWorldSpaceUi()
        {
            if (canvas != null && messageText != null)
                return;

            var canvasObject = new GameObject("VR_FeedbackCanvas");
            canvasObject.transform.SetParent(transform, false);
            canvasObject.transform.localPosition = localOffset;
            canvasObject.transform.localRotation = Quaternion.identity;
            canvasObject.transform.localScale = Vector3.one * 0.005f;

            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.enabled = false;

            var rect = canvas.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(520f, 120f);

            var textObject = new GameObject("TXT_FeedbackMessage");
            textObject.transform.SetParent(canvasObject.transform, false);
            messageText = textObject.AddComponent<Text>();
            messageText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            messageText.alignment = TextAnchor.MiddleCenter;
            messageText.fontSize = 30;
            messageText.horizontalOverflow = HorizontalWrapMode.Wrap;
            messageText.verticalOverflow = VerticalWrapMode.Truncate;

            var textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(18f, 12f);
            textRect.offsetMax = new Vector2(-18f, -12f);
        }
    }
}
