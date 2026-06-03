using UnityEngine;

namespace Scentra.PanelesVR.Feedback
{
    [RequireComponent(typeof(AudioSource))]
    public sealed class AudioFeedbackManager : MonoBehaviour
    {
        [SerializeField] private AudioClip successClip;
        [SerializeField] private AudioClip warningClip;
        [SerializeField] private AudioClip safetyClip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.45f;

        private AudioSource _audioSource;
        private AudioClip _softTone;
        private AudioClip _warningTone;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = 0.75f;
            _softTone = CreateTone("feedback_soft_tone", 660f, 0.09f);
            _warningTone = CreateTone("feedback_warning_tone", 330f, 0.12f);
        }

        public void Play(FeedbackMessage feedback)
        {
            var clip = feedback.AudioClip != null ? feedback.AudioClip : ClipFor(feedback.Type);
            if (clip != null)
                _audioSource.PlayOneShot(clip, volume);
        }

        private AudioClip ClipFor(FeedbackType type)
        {
            return type switch
            {
                FeedbackType.Success => successClip != null ? successClip : _softTone,
                FeedbackType.Safety => safetyClip != null ? safetyClip : _warningTone,
                FeedbackType.Warning => warningClip != null ? warningClip : _warningTone,
                FeedbackType.Corrective => warningClip != null ? warningClip : _warningTone,
                _ => _softTone
            };
        }

        private static AudioClip CreateTone(string name, float frequency, float seconds)
        {
            const int sampleRate = 22050;
            var samples = Mathf.CeilToInt(sampleRate * seconds);
            var data = new float[samples];
            for (var i = 0; i < samples; i++)
            {
                var envelope = 1f - i / (float)samples;
                data[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * 0.18f * envelope;
            }

            var clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
