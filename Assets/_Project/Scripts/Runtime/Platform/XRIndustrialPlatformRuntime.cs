using System.Collections.Generic;
using Scentra.PanelesVR.Core;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Platform
{
    public sealed class XRIndustrialPlatformRuntime : MonoBehaviour
    {
        [SerializeField] private PlatformPluginRegistry pluginRegistry;
        [SerializeField] private string activeModuleId = "solar_training";
        [SerializeField] private string activeScenarioId = "solar_installation_vr_full";

        private readonly List<IXRPlatformModule> _runtimeModules = new();

        public SimulationModuleDefinition ActiveModule { get; private set; }
        public XRPlatformContext Context { get; private set; }

        private void Awake()
        {
            if (GetComponent<PlatformServiceHub>() == null)
                gameObject.AddComponent<PlatformServiceHub>();

            ActiveModule = pluginRegistry != null ? pluginRegistry.FindModule(activeModuleId) : null;
            Context = new XRPlatformContext(activeModuleId, activeScenarioId, RuntimeServices.EventBus);
            ServiceRegistry.Register(this);
            ServiceRegistry.Register(Context);
        }

        private void Start()
        {
            PublishPlatformStarted();
        }

        private void OnDestroy()
        {
            foreach (var module in _runtimeModules)
                module.Shutdown();
            _runtimeModules.Clear();
        }

        public void RegisterRuntimeModule(IXRPlatformModule module)
        {
            if (module == null || _runtimeModules.Contains(module))
                return;

            _runtimeModules.Add(module);
            module.Initialize(Context);
        }

        private void PublishPlatformStarted()
        {
            Context.EventBus?.Publish(SimulationEventFactory.Create(
                "platform_started",
                "xr_industrial_platform",
                true,
                metadata: new Dictionary<string, string>
                {
                    { "module_id", activeModuleId },
                    { "scenario_id", activeScenarioId },
                    { "domain", ActiveModule != null ? ActiveModule.Domain.ToString() : XRIndustryDomain.GenericIndustrial.ToString() }
                }));
        }
    }
}
