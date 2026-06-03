using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Feedback
{
    public sealed class FeedbackManager : MonoBehaviour
    {
        [SerializeField] private FeedbackRuleDefinition[] rules;
        [SerializeField] private float minimumSecondsBetweenMessages = 0.35f;
        [SerializeField] private bool createMissingSubsystems = true;

        private HintSystem _hintSystem;
        private ProceduralFeedbackUI _proceduralFeedbackUI;
        private SafetyFeedbackSystem _safetyFeedbackSystem;
        private ContextualMessageSystem _contextualMessageSystem;
        private AudioFeedbackManager _audioFeedbackManager;
        private VisualIndicatorSystem _visualIndicatorSystem;
        private float _lastFeedbackTime = -10f;

        private void Awake()
        {
            _hintSystem = Ensure<HintSystem>();
            _proceduralFeedbackUI = Ensure<ProceduralFeedbackUI>();
            _safetyFeedbackSystem = Ensure<SafetyFeedbackSystem>();
            _contextualMessageSystem = Ensure<ContextualMessageSystem>();
            _audioFeedbackManager = Ensure<AudioFeedbackManager>();
            _visualIndicatorSystem = Ensure<VisualIndicatorSystem>();
        }

        private void OnEnable()
        {
            if (TrainingSessionRuntime.Instance != null)
                TrainingSessionRuntime.Instance.EventBus.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnDisable()
        {
            if (TrainingSessionRuntime.Instance != null)
                TrainingSessionRuntime.Instance.EventBus.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnSimulationEvent(ISimulationEvent simulationEvent)
        {
            _hintSystem?.SetContext(simulationEvent);

            var feedback = simulationEvent.EventType == SimulationEventTypes.HintRequested
                ? _hintSystem?.CreateContextualHint(simulationEvent)
                : ResolveFeedback(simulationEvent);

            if (!feedback.HasValue)
                return;

            Show(feedback.Value);
        }

        public void Show(FeedbackMessage feedback)
        {
            if (Time.unscaledTime - _lastFeedbackTime < minimumSecondsBetweenMessages && !feedback.SafetyCritical)
                return;

            _lastFeedbackTime = Time.unscaledTime;
            _contextualMessageSystem?.Show(feedback);
            _proceduralFeedbackUI?.Show(feedback);
            _audioFeedbackManager?.Play(feedback);
            _visualIndicatorSystem?.Show(feedback);

            if (feedback.SafetyCritical)
                _safetyFeedbackSystem?.ShowSafetyFeedback(feedback);
        }

        private FeedbackMessage? ResolveFeedback(ISimulationEvent evt)
        {
            var rule = FindRule(evt);
            if (rule != null)
                return FromRule(rule, evt);

            return BuiltInFeedback(evt);
        }

        private FeedbackRuleDefinition FindRule(ISimulationEvent evt)
        {
            if (rules == null)
                return null;

            foreach (var rule in rules)
            {
                if (rule == null || rule.EventType != evt.EventType)
                    continue;

                if (!string.IsNullOrWhiteSpace(rule.ErrorCode) && rule.ErrorCode != evt.ErrorCode)
                    continue;

                return rule;
            }

            return null;
        }

        private static FeedbackMessage FromRule(FeedbackRuleDefinition rule, ISimulationEvent evt)
        {
            return new FeedbackMessage(
                rule.Type,
                rule.LearnerMessage,
                rule.InstructorMessage,
                evt,
                rule.SafetyCritical,
                rule.AudioClip,
                rule.IndicatorColor,
                rule.DurationSeconds);
        }

        private static FeedbackMessage? BuiltInFeedback(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.PanelInstalled && evt.Correct == true)
                return Create(FeedbackType.Success, "Panel correctamente instalado.", "Refuerza que la alineacion fue correcta.", evt, false, new Color(0.12f, 0.78f, 0.34f), 3f);
            if (evt.EventType == SimulationEventTypes.PanelMisaligned)
                return Create(FeedbackType.Corrective, "Panel mal alineado. Ajusta posicion e inclinacion.", "Pide comparar el borde del panel con la guia del techo.", evt, false, new Color(1f, 0.62f, 0.08f), 4f);
            if (evt.EventType == SimulationEventTypes.PanelPlaced && evt.Correct == false)
                return Create(FeedbackType.Warning, "Panel fuera de zona. Busca el area marcada de instalacion.", "Orienta al estudiante hacia el snap zone correcto.", evt, false, new Color(1f, 0.72f, 0.08f), 4f);
            if (evt.EventType == SimulationEventTypes.PolarityError)
                return Create(FeedbackType.Corrective, "Polaridad incorrecta.", "Explica positivo con positivo y negativo con negativo antes de energizar.", evt, false, new Color(1f, 0.28f, 0.08f), 4f);
            if (evt.EventType == SimulationEventTypes.SafetyViolation)
            {
                if (evt.Metadata.TryGetValue("safety_message", out var safetyMessage))
                {
                    var instructor = evt.Metadata.TryGetValue("recommendation", out var recommendation)
                        ? recommendation
                        : "Corrige el riesgo antes de continuar.";
                    return Create(FeedbackType.Safety, safetyMessage, instructor, evt, true, new Color(1f, 0.05f, 0.03f), 5f);
                }

                return Create(FeedbackType.Safety, "Conexion peligrosa detectada.", "Deten la accion y revisa el estado de energia antes de continuar.", evt, true, new Color(1f, 0.05f, 0.03f), 5f);
            }
            if (evt.EventType == SimulationEventTypes.ProcedureError)
            {
                if (evt.ErrorCode == "panel_must_be_installed_before_wiring")
                    return Create(FeedbackType.Procedural, "Instala el panel antes de conectar los cables.", "Refuerza la secuencia panel primero, cableado despues.", evt, false, new Color(0.95f, 0.45f, 0.08f), 4f);
                if (evt.ErrorCode == "positive_cable_required_before_negative")
                    return Create(FeedbackType.Procedural, "Conecta primero el cable positivo.", "Refuerza el orden de cableado DC.", evt, false, new Color(0.95f, 0.45f, 0.08f), 4f);
                if (evt.ErrorCode == "step_skipped" || evt.ErrorCode == "missing_required_previous_step")
                    return Create(FeedbackType.Procedural, "Completa primero el paso indicado por la guia.", "Bloquea avance hasta recuperar la secuencia correcta.", evt, false, new Color(0.95f, 0.45f, 0.08f), 4f);
                if (evt.ErrorCode == "activation_before_electrical_validation")
                    return Create(FeedbackType.Safety, "No actives el sistema sin validar polaridad y conexiones.", "Refuerza bloqueo de activacion insegura.", evt, true, new Color(1f, 0.05f, 0.03f), 5f);

                return Create(FeedbackType.Procedural, "Debes fijar el soporte primero.", "Refuerza la secuencia correcta del procedimiento.", evt, false, new Color(0.95f, 0.45f, 0.08f), 4f);
            }
            if (evt.EventType == SimulationEventTypes.CableConnected && evt.Correct == true)
                return Create(FeedbackType.Success, "Cable conectado correctamente.", "Confirma continuidad de procedimiento.", evt, false, new Color(0.12f, 0.78f, 0.34f), 3f);
            if (evt.EventType == SimulationEventTypes.ProcedureStepCompleted)
                return Create(FeedbackType.Procedural, "Paso completado.", "Indica el siguiente paso sin interrumpir.", evt, false, new Color(0.15f, 0.46f, 0.95f), 2.5f);
            if (evt.EventType == SimulationEventTypes.EvaluationFinalized && evt.Metadata.TryGetValue("final_score", out var finalScore))
                return Create(FeedbackType.Procedural, $"Evaluacion final: {finalScore}/100.", "Resume fortalezas y errores principales.", evt, false, new Color(0.15f, 0.46f, 0.95f), 5f);
            return null;
        }

        private static FeedbackMessage Create(FeedbackType type, string learner, string instructor, ISimulationEvent evt, bool safetyCritical, Color color, float duration)
        {
            return new FeedbackMessage(type, learner, instructor, evt, safetyCritical, null, color, duration);
        }

        private TComponent Ensure<TComponent>() where TComponent : Component
        {
            var component = GetComponent<TComponent>();
            if (component != null || !createMissingSubsystems)
                return component;

            return gameObject.AddComponent<TComponent>();
        }
    }
}
