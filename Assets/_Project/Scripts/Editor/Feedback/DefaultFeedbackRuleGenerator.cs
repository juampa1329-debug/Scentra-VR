using System.IO;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Feedback;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.Feedback
{
    public static class DefaultFeedbackRuleGenerator
    {
        private const string RulesFolder = "Assets/_Project/ScriptableObjects/Feedback";

        [MenuItem("Scentra/Feedback/Create Default Educational Feedback Rules")]
        public static void CreateDefaultRules()
        {
            Directory.CreateDirectory(RulesFolder);
            CreateRule("FBK_PanelInstalled", SimulationEventTypes.PanelInstalled, string.Empty, FeedbackType.Success, "Panel correctamente instalado.", "Refuerza alineacion, secuencia y cuidado del equipo.", false, new Color(0.12f, 0.78f, 0.34f), 3f);
            CreateRule("FBK_PanelMisaligned", SimulationEventTypes.PanelMisaligned, string.Empty, FeedbackType.Corrective, "Panel mal alineado. Ajusta posicion e inclinacion.", "Pide comparar el marco con la zona guia.", false, new Color(1f, 0.62f, 0.08f), 4f);
            CreateRule("FBK_PanelOutsideZone", SimulationEventTypes.PanelPlaced, "panel_outside_zone", FeedbackType.Warning, "Panel fuera de zona. Busca el area marcada de instalacion.", "Orienta hacia el snap zone correcto.", false, new Color(1f, 0.72f, 0.08f), 4f);
            CreateRule("FBK_ProcedureError", SimulationEventTypes.ProcedureError, string.Empty, FeedbackType.Procedural, "Debes fijar el soporte primero.", "Refuerza el orden correcto del procedimiento.", false, new Color(0.95f, 0.45f, 0.08f), 4f);
            CreateRule("FBK_PolarityError", SimulationEventTypes.PolarityError, string.Empty, FeedbackType.Corrective, "Polaridad incorrecta.", "Explica positivo con positivo y negativo con negativo.", false, new Color(1f, 0.28f, 0.08f), 4f);
            CreateRule("FBK_SafetyViolation", SimulationEventTypes.SafetyViolation, string.Empty, FeedbackType.Safety, "Conexion peligrosa detectada.", "Deten la accion y revisa energia, PPE y procedimiento.", true, new Color(1f, 0.05f, 0.03f), 5f);
            CreateRule("FBK_CableConnected", SimulationEventTypes.CableConnected, string.Empty, FeedbackType.Success, "Cable conectado correctamente.", "Confirma continuidad del procedimiento.", false, new Color(0.12f, 0.78f, 0.34f), 3f);
            CreateRule("FBK_IncompleteConnection", SimulationEventTypes.ElectricalConnectionIncomplete, string.Empty, FeedbackType.Warning, "Conexion incompleta.", "Indica que debe acercar el conector hasta que encaje.", false, new Color(1f, 0.72f, 0.08f), 3.5f);
            CreateRule("FBK_WrongSocket", SimulationEventTypes.WrongSocket, string.Empty, FeedbackType.Corrective, "Socket incorrecto.", "Pide identificar el puerto correcto antes de conectar.", false, new Color(1f, 0.55f, 0.08f), 4f);
            CreateRule("FBK_CableMismatch", SimulationEventTypes.CableMismatch, string.Empty, FeedbackType.Corrective, "Cable no compatible.", "Pide usar el cable adecuado para la conexion.", false, new Color(1f, 0.55f, 0.08f), 4f);
            CreateRule("FBK_DangerousConnection", SimulationEventTypes.DangerousConnection, string.Empty, FeedbackType.Safety, "Conexion peligrosa detectada.", "Deten la accion y desenergiza el sistema.", true, new Color(1f, 0.05f, 0.03f), 5f);
            CreateRule("FBK_StepCompleted", SimulationEventTypes.ProcedureStepCompleted, string.Empty, FeedbackType.Procedural, "Paso completado.", "Indica el siguiente paso sin interrumpir.", false, new Color(0.15f, 0.46f, 0.95f), 2.5f);
            CreateRule("FBK_EvaluationFinalized", SimulationEventTypes.EvaluationFinalized, string.Empty, FeedbackType.Procedural, "Evaluacion final generada.", "Presenta el resultado y recomienda repetir los pasos fallidos.", false, new Color(0.15f, 0.46f, 0.95f), 5f);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void CreateRule(string assetName, string eventType, string errorCode, FeedbackType type, string learnerMessage, string instructorMessage, bool safetyCritical, Color color, float durationSeconds)
        {
            var path = $"{RulesFolder}/{assetName}.asset";
            var rule = AssetDatabase.LoadAssetAtPath<FeedbackRuleDefinition>(path);
            if (rule == null)
            {
                rule = ScriptableObject.CreateInstance<FeedbackRuleDefinition>();
                AssetDatabase.CreateAsset(rule, path);
            }

            rule.RuleId = assetName;
            rule.EventType = eventType;
            rule.ErrorCode = errorCode;
            rule.Type = type;
            rule.LearnerMessage = learnerMessage;
            rule.InstructorMessage = instructorMessage;
            rule.SafetyCritical = safetyCritical;
            rule.IndicatorColor = color;
            rule.DurationSeconds = durationSeconds;
            EditorUtility.SetDirty(rule);
        }
    }
}
