using System.Collections.Generic;
using System.IO;
using Scentra.PanelesVR.Platform;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.Platform
{
    public static class PlatformArchitectureInstaller
    {
        private const string PlatformFolder = "Assets/_Project/ScriptableObjects/Platform";
        private const string ModulesFolder = PlatformFolder + "/Modules";
        private const string ScenariosFolder = PlatformFolder + "/Scenarios";
        private const string RegistryPath = PlatformFolder + "/XRIndustrialPlatformRegistry.asset";

        [MenuItem("Scentra/Platform/Install Enterprise Platform Registry")]
        public static void Install()
        {
            Directory.CreateDirectory(ModulesFolder);
            Directory.CreateDirectory(ScenariosFolder);

            var solarScenario = CreateScenario("SCN_SolarInstallationVR", "solar_installation_vr_full", "Solar Installation VR", XRIndustryDomain.SolarTraining, "Assets/_Project/Scenes/Training/SCN_InstalacionPanelesVR_MVP.unity", 30, true);
            var maintenanceScenario = CreateScenario("SCN_IndustrialMaintenance_Template", "industrial_maintenance_template", "Industrial Maintenance Template", XRIndustryDomain.IndustrialMaintenance, string.Empty, 20, true);
            var electricalScenario = CreateScenario("SCN_ElectricalTraining_Template", "electrical_training_template", "Electrical Training Template", XRIndustryDomain.ElectricalTraining, string.Empty, 25, true);
            var safetyScenario = CreateScenario("SCN_SafetyTraining_Template", "safety_training_template", "Safety Training Template", XRIndustryDomain.SafetyTraining, string.Empty, 15, false);

            var solar = CreateModule("MOD_SolarTraining", "solar_training", "Solar Training", XRIndustryDomain.SolarTraining, solarScenario,
                XRPlatformCapability.XRInteractions,
                XRPlatformCapability.ProceduralValidation,
                XRPlatformCapability.Assessment,
                XRPlatformCapability.Analytics,
                XRPlatformCapability.Safety,
                XRPlatformCapability.Electrical,
                XRPlatformCapability.Tools,
                XRPlatformCapability.AIInstructor,
                XRPlatformCapability.LMS,
                XRPlatformCapability.AssetPipeline);

            var maintenance = CreateModule("MOD_IndustrialMaintenance", "industrial_maintenance", "Industrial Maintenance", XRIndustryDomain.IndustrialMaintenance, maintenanceScenario,
                XRPlatformCapability.XRInteractions,
                XRPlatformCapability.ProceduralValidation,
                XRPlatformCapability.Assessment,
                XRPlatformCapability.Analytics,
                XRPlatformCapability.Safety,
                XRPlatformCapability.Tools,
                XRPlatformCapability.AssetPipeline);

            var electrical = CreateModule("MOD_ElectricalTraining", "electrical_training", "Electrical Training", XRIndustryDomain.ElectricalTraining, electricalScenario,
                XRPlatformCapability.XRInteractions,
                XRPlatformCapability.ProceduralValidation,
                XRPlatformCapability.Assessment,
                XRPlatformCapability.Analytics,
                XRPlatformCapability.Safety,
                XRPlatformCapability.Electrical,
                XRPlatformCapability.Tools,
                XRPlatformCapability.AIInstructor);

            var safety = CreateModule("MOD_SafetyTraining", "safety_training", "Safety Training", XRIndustryDomain.SafetyTraining, safetyScenario,
                XRPlatformCapability.XRInteractions,
                XRPlatformCapability.ProceduralValidation,
                XRPlatformCapability.Assessment,
                XRPlatformCapability.Analytics,
                XRPlatformCapability.Safety,
                XRPlatformCapability.AIInstructor);

            var registry = AssetDatabase.LoadAssetAtPath<PlatformPluginRegistry>(RegistryPath);
            if (registry == null)
            {
                registry = ScriptableObject.CreateInstance<PlatformPluginRegistry>();
                AssetDatabase.CreateAsset(registry, RegistryPath);
            }

            var serialized = new SerializedObject(registry);
            var modules = serialized.FindProperty("modules");
            var moduleList = new List<SimulationModuleDefinition> { solar, maintenance, electrical, safety };
            modules.arraySize = moduleList.Count;
            for (var index = 0; index < moduleList.Count; index++)
                modules.GetArrayElementAtIndex(index).objectReferenceValue = moduleList[index];
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(registry);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Installed enterprise XR platform registry.");
        }

        private static ScenarioDefinition CreateScenario(string assetName, string scenarioId, string displayName, XRIndustryDomain domain, string scenePath, int minutes, bool certificationEligible)
        {
            var path = $"{ScenariosFolder}/{assetName}.asset";
            var scenario = AssetDatabase.LoadAssetAtPath<ScenarioDefinition>(path);
            if (scenario == null)
            {
                scenario = ScriptableObject.CreateInstance<ScenarioDefinition>();
                AssetDatabase.CreateAsset(scenario, path);
            }

            scenario.ScenarioId = scenarioId;
            scenario.DisplayName = displayName;
            scenario.Domain = domain;
            scenario.ScenePath = scenePath;
            scenario.RecommendedDurationMinutes = minutes;
            scenario.CertificationEligible = certificationEligible;
            EditorUtility.SetDirty(scenario);
            return scenario;
        }

        private static SimulationModuleDefinition CreateModule(string assetName, string moduleId, string displayName, XRIndustryDomain domain, ScenarioDefinition scenario, params XRPlatformCapability[] capabilities)
        {
            var path = $"{ModulesFolder}/{assetName}.asset";
            var module = AssetDatabase.LoadAssetAtPath<SimulationModuleDefinition>(path);
            if (module == null)
            {
                module = ScriptableObject.CreateInstance<SimulationModuleDefinition>();
                AssetDatabase.CreateAsset(module, path);
            }

            module.ModuleId = moduleId;
            module.DisplayName = displayName;
            module.Domain = domain;
            module.RequiredCapabilities = new List<XRPlatformCapability>(capabilities);
            module.Scenarios = new List<ScenarioDefinition> { scenario };
            EditorUtility.SetDirty(module);
            return module;
        }
    }
}
