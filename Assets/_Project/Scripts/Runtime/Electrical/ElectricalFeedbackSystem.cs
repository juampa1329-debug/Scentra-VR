using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using UnityEngine;

namespace Scentra.PanelesVR.Electrical
{
    public sealed class ElectricalFeedbackSystem : MonoBehaviour
    {
        [SerializeField] private FeedbackManager feedbackManager;

        private void Awake()
        {
            if (feedbackManager == null)
                feedbackManager = FindFirstObjectByType<FeedbackManager>();
        }

        private void OnEnable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnDisable()
        {
            TrainingSessionRuntime.Instance?.EventBus.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            if (feedbackManager == null)
                return;

            var message = Resolve(evt);
            if (message.HasValue)
                feedbackManager.Show(message.Value);
        }

        private static FeedbackMessage? Resolve(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.CableConnected)
                return Create(FeedbackType.Success, "Conexion correcta.", "La polaridad y el socket coinciden.", evt, false, new Color(0.12f, 0.78f, 0.34f));
            if (evt.EventType == SimulationEventTypes.PolarityError)
                return Create(FeedbackType.Corrective, "Polaridad invertida.", "Corrige el cable positivo/negativo antes de continuar.", evt, false, new Color(1f, 0.28f, 0.08f));
            if (evt.EventType == SimulationEventTypes.ElectricalConnectionIncomplete)
                return Create(FeedbackType.Warning, "Conexion incompleta.", "Acerca el conector hasta que encaje en el socket.", evt, false, new Color(1f, 0.72f, 0.08f));
            if (evt.EventType == SimulationEventTypes.WrongSocket)
                return Create(FeedbackType.Corrective, "Socket incorrecto.", "Busca el puerto correspondiente al cable.", evt, false, new Color(1f, 0.55f, 0.08f));
            if (evt.EventType == SimulationEventTypes.CableMismatch)
                return Create(FeedbackType.Corrective, "Cable no compatible.", "Usa el cable correcto para este tipo de conexion.", evt, false, new Color(1f, 0.55f, 0.08f));
            if (evt.EventType == SimulationEventTypes.DangerousConnection || evt.EventType == SimulationEventTypes.SafetyViolation && evt.ErrorCode == "dangerous_energized_connection")
                return Create(FeedbackType.Safety, "Conexion peligrosa detectada.", "Desenergiza el sistema antes de conectar.", evt, true, new Color(1f, 0.05f, 0.03f));

            return null;
        }

        private static FeedbackMessage Create(FeedbackType type, string learner, string instructor, ISimulationEvent evt, bool safetyCritical, Color color)
        {
            return new FeedbackMessage(type, learner, instructor, evt, safetyCritical, null, color, safetyCritical ? 5f : 3.5f);
        }
    }
}
