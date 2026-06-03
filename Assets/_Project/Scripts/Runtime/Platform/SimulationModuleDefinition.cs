using System.Collections.Generic;
using Scentra.PanelesVR.AssetPipeline;
using Scentra.PanelesVR.Procedure;
using UnityEngine;

namespace Scentra.PanelesVR.Platform
{
    [CreateAssetMenu(menuName = "Scentra/Platform/Simulation Module")]
    public sealed class SimulationModuleDefinition : ScriptableObject
    {
        public string ModuleId = "simulation_module";
        public string DisplayName = "Simulation Module";
        public XRIndustryDomain Domain = XRIndustryDomain.GenericIndustrial;
        public List<XRPlatformCapability> RequiredCapabilities = new();
        public List<TrainingModuleDefinition> Procedures = new();
        public GeneratedXrAssetRegistry AssetRegistry;
        public List<ScenarioDefinition> Scenarios = new();
    }
}
