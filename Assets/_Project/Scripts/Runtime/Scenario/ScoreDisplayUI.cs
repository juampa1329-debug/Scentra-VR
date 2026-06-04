using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;
using UnityEngine.UI;

namespace Scentra.PanelesVR.Scenario
{
    public sealed class ScoreDisplayUI : MonoBehaviour
    {
        [SerializeField] private Text scoreText;
        [SerializeField] private Canvas canvas;
        [SerializeField] private Vector3 localOffset = new(-1.65f, 1.35f, 1.05f);
        [SerializeField] private bool showDetailedMetricsDuringTraining;
        [SerializeField] private bool showScoreDuringTraining;

        private float _finalScore = 100f;
        private float _safetyScore = 100f;
        private float _procedureScore = 100f;
        private float _precisionScore = 100f;
        private float _timeScore = 100f;
        private string _grade = "A";
        private string _status = "Listo";
        private string _currentStep = "Toma el panel";
        private string _lastError = "Sin errores";
        private string _hint = "Instala el panel y conecta los cables DC.";
        private int _errorCount;
        private float _procedureProgress;
        private bool _panelInstalled;
        private bool _positiveConnected;
        private bool _negativeConnected;

        private void Awake()
        {
            EnsureWorldSpaceUi();
            Render();
        }

        private void OnEnable()
        {
            RuntimeServices.Subscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnDisable()
        {
            RuntimeServices.Unsubscribe(SimulationEventTypes.Any, OnSimulationEvent);
        }

        private void OnSimulationEvent(ISimulationEvent evt)
        {
            if (evt.EventType == SimulationEventTypes.ScoreUpdated)
            {
                ApplyScoreMetadata(evt);
                _status = "Evaluando";
                Render();
            }
            else if (evt.EventType == SimulationEventTypes.EvaluationFinalized)
            {
                ApplyScoreMetadata(evt);
                _status = "Finalizado";
                Render();
            }
            else
            {
                ApplyProcedureMetadata(evt);
                Render();
            }
        }

        private void Render()
        {
            if (scoreText == null)
                return;

            var progress = CalculateProgress();
            if (_status == "Finalizado" || showDetailedMetricsDuringTraining)
            {
                scoreText.text =
                    $"Evaluacion: {_finalScore:0.0}/100  Nota: {_grade}\n" +
                    $"Seguridad {_safetyScore:0} | Procedimiento {_procedureScore:0} | Precision {_precisionScore:0} | Tiempo {_timeScore:0}\n" +
                    $"Paso: {_currentStep}\n" +
                    $"Progreso: {progress:0}%  Errores: {_errorCount}\n" +
                    $"Feedback: {_lastError}\n" +
                    $"Guia: {_hint}\n" +
                    $"Estado: {_status}";
                return;
            }

            var scoreLine = showScoreDuringTraining ? $"Score actual: {_finalScore:0.0}/100\n" : string.Empty;
            scoreText.text =
                $"{scoreLine}" +
                $"Paso actual: {_currentStep}\n" +
                $"Progreso: {progress:0}%\n" +
                $"Feedback: {_lastError}\n" +
                $"Guia: {_hint}\n" +
                $"Estado: {_status}";
        }

        private void ApplyScoreMetadata(ISimulationEvent evt)
        {
            ApplyFloat(evt, "final_score", ref _finalScore);
            ApplyFloat(evt, "safety_score", ref _safetyScore);
            ApplyFloat(evt, "procedure_score", ref _procedureScore);
            ApplyFloat(evt, "precision_score", ref _precisionScore);
            ApplyFloat(evt, "time_score", ref _timeScore);

            if (evt.Metadata.TryGetValue("grade", out var grade))
                _grade = grade;
        }

        private void ApplyProcedureMetadata(ISimulationEvent evt)
        {
            if (evt.Metadata.TryGetValue("progress", out var progressText) && float.TryParse(progressText, out var progressValue))
                _procedureProgress = Mathf.Clamp01(progressValue);

            if (evt.EventType == SimulationEventTypes.ObjectGrabbed)
            {
                _currentStep = "Mueve el panel a la zona de instalacion";
                _hint = "Mantiene el panel estable y alinealo con la guia.";
                _status = "Panel tomado";
            }
            else if (evt.EventType == SimulationEventTypes.ObjectMoved)
            {
                _currentStep = "Instala el panel en el snap zone";
                _hint = "Suelta el panel cuando el marco coincida con la zona.";
                _status = "Panel en movimiento";
            }
            else if (evt.EventType == SimulationEventTypes.PanelInstalled && evt.Correct == true)
            {
                _panelInstalled = true;
                _currentStep = "Conecta cable positivo";
                _lastError = "Panel correctamente instalado";
                _hint = "Conecta positivo con socket positivo antes del negativo.";
                _status = "Panel instalado";
            }
            else if (evt.EventType == SimulationEventTypes.CableConnected && evt.Correct == true)
            {
                if (evt.Metadata.TryGetValue("actual_polarity", out var polarity) && polarity == "Positive")
                {
                    _positiveConnected = true;
                    _currentStep = "Conecta cable negativo";
                    _lastError = "Cable positivo conectado";
                    _hint = "Ahora conecta negativo con socket negativo.";
                }
                else if (evt.Metadata.TryGetValue("actual_polarity", out polarity) && polarity == "Negative")
                {
                    _negativeConnected = true;
                    _currentStep = "Finaliza la evaluacion";
                    _lastError = "Cable negativo conectado";
                    _hint = "El sistema generara la evaluacion final.";
                }

                _status = "Cableado validado";
            }
            else if (evt.EventType == SimulationEventTypes.ProcedureStepStarted)
            {
                _currentStep = LabelForStep(evt.StepId);
                if (evt.Metadata.TryGetValue("step_name", out var stepName))
                    _currentStep = stepName;
            }
            else if (evt.EventType == SimulationEventTypes.HintRequested)
            {
                _hint = "Revisa la guia visual y completa el paso actual.";
            }
            else if (evt.Correct == false || !string.IsNullOrWhiteSpace(evt.ErrorCode))
            {
                _errorCount++;
                _lastError = string.IsNullOrWhiteSpace(evt.ErrorCode) ? evt.EventType : evt.ErrorCode;
                _status = "Correccion requerida";
            }
        }

        private float CalculateProgress()
        {
            if (_procedureProgress > 0f)
                return _procedureProgress * 100f;

            var completed = 0;
            if (_panelInstalled)
                completed++;
            if (_positiveConnected)
                completed++;
            if (_negativeConnected)
                completed++;

            return completed / 3f * 100f;
        }

        private static void ApplyFloat(ISimulationEvent evt, string key, ref float value)
        {
            if (evt.Metadata.TryGetValue(key, out var text) && float.TryParse(text, out var parsed))
                value = parsed;
        }

        private static string LabelForStep(string stepId)
        {
            return stepId switch
            {
                "panel_grab" => "Toma el panel",
                "panel_move" => "Mueve el panel",
                "panel_install" => "Instala el panel",
                "connect_positive" => "Conecta cable positivo",
                "connect_negative" => "Conecta cable negativo",
                "verify_ppe" => "Verificar EPP",
                "verify_structure" => "Verificar estructura",
                "install_support" => "Instalar soporte",
                "fix_support" => "Fijar soporte",
                "validate_polarity" => "Validar polaridad",
                "verify_connections" => "Verificar conexiones",
                "activate_system" => "Activar sistema",
                "dc_wiring" => "Valida cableado DC",
                _ => string.IsNullOrWhiteSpace(stepId) ? "Procedimiento activo" : stepId
            };
        }

        private void EnsureWorldSpaceUi()
        {
            if (canvas != null && scoreText != null)
                return;

            var canvasObject = new GameObject("VR_ScoreCanvas");
            canvasObject.transform.SetParent(transform, false);
            canvasObject.transform.localPosition = localOffset;
            canvasObject.transform.localRotation = Quaternion.identity;
            canvasObject.transform.localScale = Vector3.one * 0.0045f;

            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            var rect = canvas.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(560f, 210f);

            var textObject = new GameObject("TXT_Score");
            textObject.transform.SetParent(canvasObject.transform, false);
            scoreText = textObject.AddComponent<Text>();
            scoreText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            scoreText.alignment = TextAnchor.MiddleLeft;
            scoreText.fontSize = 22;
            scoreText.color = new Color(0.9f, 0.95f, 1f, 1f);
            scoreText.horizontalOverflow = HorizontalWrapMode.Wrap;
            scoreText.verticalOverflow = VerticalWrapMode.Truncate;

            var textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(18f, 12f);
            textRect.offsetMax = new Vector2(-18f, -12f);
        }
    }
}
