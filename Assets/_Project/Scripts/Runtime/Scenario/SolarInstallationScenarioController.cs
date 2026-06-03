using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Scenario
{
    public sealed class SolarInstallationScenarioController : MonoBehaviour
    {
        [SerializeField] private bool completeSessionAutomatically;

        private bool _panelInstalled;
        private bool _positiveCableConnected;
        private bool _negativeCableConnected;
        private bool _completed;

        public bool PanelInstalled => _panelInstalled;
        public bool PositiveCableConnected => _positiveCableConnected;
        public bool NegativeCableConnected => _negativeCableConnected;
        public bool Completed => _completed;

        public float Progress01
        {
            get
            {
                var completed = 0;
                if (_panelInstalled)
                    completed++;
                if (_positiveCableConnected)
                    completed++;
                if (_negativeCableConnected)
                    completed++;
                return completed / 3f;
            }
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
            if (evt.EventType == SimulationEventTypes.PanelInstalled && evt.Correct == true)
                _panelInstalled = true;

            if (evt.EventType == SimulationEventTypes.CableConnected && evt.Correct == true)
            {
                if (!_panelInstalled)
                {
                    PublishProcedureError(evt.ObjectId, "panel_must_be_installed_before_wiring");
                    return;
                }

                if (evt.Metadata.TryGetValue("actual_polarity", out var polarity))
                {
                    if (polarity == "Positive")
                        _positiveCableConnected = true;
                    else if (polarity == "Negative")
                    {
                        if (!_positiveCableConnected)
                        {
                            PublishProcedureError(evt.ObjectId, "positive_cable_required_before_negative");
                            return;
                        }

                        _negativeCableConnected = true;
                    }
                }
            }

            if (completeSessionAutomatically)
                TryComplete();
        }

        private void TryComplete()
        {
            if (_completed || !_panelInstalled || !_positiveCableConnected || !_negativeCableConnected)
                return;

            _completed = true;
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.SessionCompleted,
                "solar_installation_scenario",
                true,
                metadata: new Dictionary<string, string>
                {
                    { "panel_installed", _panelInstalled.ToString() },
                    { "positive_cable_connected", _positiveCableConnected.ToString() },
                    { "negative_cable_connected", _negativeCableConnected.ToString() },
                    { "progress", Progress01.ToString("0.00") }
                }));
        }

        private static void PublishProcedureError(string objectId, string errorCode)
        {
            TrainingSessionRuntime.Instance?.EventBus.Publish(SimulationEventFactory.Create(
                SimulationEventTypes.ProcedureError,
                objectId,
                false,
                errorCode,
                stepId: "dc_wiring"));
        }
    }
}
