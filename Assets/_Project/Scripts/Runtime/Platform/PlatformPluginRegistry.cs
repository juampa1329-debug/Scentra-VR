using System.Collections.Generic;
using UnityEngine;

namespace Scentra.PanelesVR.Platform
{
    [CreateAssetMenu(menuName = "Scentra/Platform/Plugin Registry")]
    public sealed class PlatformPluginRegistry : ScriptableObject
    {
        [SerializeField] private List<SimulationModuleDefinition> modules = new();

        public IReadOnlyList<SimulationModuleDefinition> Modules => modules;

        public SimulationModuleDefinition FindModule(string moduleId)
        {
            return modules.Find(module => module != null && module.ModuleId == moduleId);
        }
    }
}
