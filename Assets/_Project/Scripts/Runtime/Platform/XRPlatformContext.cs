using Scentra.PanelesVR.Events;

namespace Scentra.PanelesVR.Platform
{
    public sealed class XRPlatformContext
    {
        public XRPlatformContext(string simulatorId, string scenarioId, ISimulationEventBus eventBus)
        {
            SimulatorId = simulatorId;
            ScenarioId = scenarioId;
            EventBus = eventBus;
        }

        public string SimulatorId { get; }
        public string ScenarioId { get; }
        public ISimulationEventBus EventBus { get; }
    }
}
