using System.Collections.Generic;
using System.IO;
using Scentra.PanelesVR.Assessment;
using Scentra.PanelesVR.Events;
using Scentra.PanelesVR.Procedure;
using UnityEditor;
using UnityEngine;

namespace Scentra.PanelesVR.EditorTools.Procedure
{
    public static class SolarProcedureConfigurationInstaller
    {
        private const string ProcedureFolder = "Assets/_Project/ScriptableObjects/ProcedureDefinitions/SolarInstallation";
        private const string AssessmentFolder = "Assets/_Project/ScriptableObjects/AssessmentProfiles";
        private const string ProcedurePath = ProcedureFolder + "/PRC_SolarInstallationIndustrial.asset";
        private const string AssessmentPath = AssessmentFolder + "/ASP_SolarInstallationIndustrial.asset";

        [MenuItem("Scentra/Procedure/Install Solar Data-Driven Configuration")]
        public static void Install()
        {
            var procedure = EnsureSolarProcedureDefinition();
            AssignToOpenScene(procedure);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Installed solar data-driven procedure configuration.");
        }

        public static ProcedureDefinition EnsureSolarProcedureDefinition()
        {
            Directory.CreateDirectory(ProcedureFolder);
            Directory.CreateDirectory(AssessmentFolder);

            var assessment = EnsureAssessmentProfile();
            var steps = new List<ProcedureStepDefinition>
            {
                EnsureStep("STEP_01_VerifyPPE", ProcedureStepIds.VerifyPpe, "Verificar EPP", SimulationEventTypes.PpeVerified, 1, true),
                EnsureStep("STEP_02_VerifyStructure", ProcedureStepIds.VerifyStructure, "Verificar estructura", SimulationEventTypes.StructureVerified, 2, true, ProcedureStepIds.VerifyPpe),
                EnsureStep("STEP_03_InstallSupport", ProcedureStepIds.InstallSupport, "Instalar soporte", SimulationEventTypes.SupportInstalled, 3, false, ProcedureStepIds.VerifyStructure),
                EnsureStep("STEP_04_FixSupport", ProcedureStepIds.FixSupport, "Fijar soporte", SimulationEventTypes.SupportFixed, 4, true, ProcedureStepIds.InstallSupport),
                EnsureStep("STEP_05_InstallPanel", ProcedureStepIds.InstallPanel, "Instalar panel", SimulationEventTypes.PanelInstalled, 5, false, ProcedureStepIds.FixSupport),
                EnsureStep("STEP_06_ConnectPositive", ProcedureStepIds.ConnectPositive, "Conectar positivo", SimulationEventTypes.CableConnected, 6, true, ProcedureStepIds.InstallPanel),
                EnsureStep("STEP_07_ConnectNegative", ProcedureStepIds.ConnectNegative, "Conectar negativo", SimulationEventTypes.CableConnected, 7, true, ProcedureStepIds.ConnectPositive),
                EnsureStep("STEP_08_ValidatePolarity", ProcedureStepIds.ValidatePolarity, "Validar polaridad", SimulationEventTypes.PolarityVerified, 8, true, ProcedureStepIds.ConnectNegative),
                EnsureStep("STEP_09_VerifyConnections", ProcedureStepIds.VerifyConnections, "Verificar conexiones", SimulationEventTypes.ConnectionsVerified, 9, true, ProcedureStepIds.ValidatePolarity),
                EnsureStep("STEP_10_ActivateSystem", ProcedureStepIds.ActivateSystem, "Activar sistema", SimulationEventTypes.SystemActivated, 10, true, ProcedureStepIds.VerifyConnections)
            };

            var procedure = AssetDatabase.LoadAssetAtPath<ProcedureDefinition>(ProcedurePath);
            if (procedure == null)
            {
                procedure = ScriptableObject.CreateInstance<ProcedureDefinition>();
                AssetDatabase.CreateAsset(procedure, ProcedurePath);
            }

            procedure.ProcedureId = "solar_installation_full";
            procedure.DisplayName = "Instalacion industrial de panel solar";
            procedure.AssessmentProfile = assessment;
            procedure.Steps = steps;
            EditorUtility.SetDirty(procedure);
            return procedure;
        }

        public static void AssignTo(Component procedureManager, Component evaluationManager)
        {
            var procedure = EnsureSolarProcedureDefinition();

            if (procedureManager != null)
            {
                var serializedProcedure = new SerializedObject(procedureManager);
                var definition = serializedProcedure.FindProperty("procedureDefinition");
                if (definition != null)
                    definition.objectReferenceValue = procedure;
                serializedProcedure.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(procedureManager);
            }

            if (evaluationManager != null)
            {
                var serializedEvaluation = new SerializedObject(evaluationManager);
                var profile = serializedEvaluation.FindProperty("profile");
                if (profile != null)
                    profile.objectReferenceValue = procedure.AssessmentProfile;
                serializedEvaluation.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(evaluationManager);
            }
        }

        private static void AssignToOpenScene(ProcedureDefinition procedure)
        {
            foreach (var manager in Object.FindObjectsByType<MultiStepProcedureManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var serialized = new SerializedObject(manager);
                var definition = serialized.FindProperty("procedureDefinition");
                if (definition != null)
                    definition.objectReferenceValue = procedure;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(manager);
            }

            foreach (var evaluation in Object.FindObjectsByType<EvaluationManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                var serialized = new SerializedObject(evaluation);
                var profile = serialized.FindProperty("profile");
                if (profile != null)
                    profile.objectReferenceValue = procedure.AssessmentProfile;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(evaluation);
            }
        }

        private static AssessmentProfile EnsureAssessmentProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<AssessmentProfile>(AssessmentPath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<AssessmentProfile>();
                AssetDatabase.CreateAsset(profile, AssessmentPath);
            }

            profile.SafetyWeight = 0.4f;
            profile.ProcedureWeight = 0.3f;
            profile.PrecisionWeight = 0.2f;
            profile.TimeWeight = 0.1f;
            profile.TargetCompletionSeconds = 900f;
            profile.MaximumCompletionSeconds = 1500f;
            profile.ExpectedProcedureSteps = 10;
            profile.PassingScore = 80f;
            profile.MaxHintsBeforePenalty = 3;
            profile.HintPenalty = 2f;
            profile.MinorErrorPenalty = 2f;
            profile.MajorErrorPenalty = 8f;
            profile.CriticalErrorPenalty = 20f;
            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static ProcedureStepDefinition EnsureStep(string assetName, string stepId, string displayName, string expectedEventType, int order, bool safetyCritical, params string[] requiredPreviousSteps)
        {
            var path = $"{ProcedureFolder}/{assetName}.asset";
            var step = AssetDatabase.LoadAssetAtPath<ProcedureStepDefinition>(path);
            if (step == null)
            {
                step = ScriptableObject.CreateInstance<ProcedureStepDefinition>();
                AssetDatabase.CreateAsset(step, path);
            }

            step.StepId = stepId;
            step.DisplayName = displayName;
            step.ExpectedEventType = expectedEventType;
            step.OrderIndex = order;
            step.SafetyCritical = safetyCritical;
            step.RequiredEventTypes = new List<string> { expectedEventType };
            step.ForbiddenEventTypes = new List<string>();
            step.RequiredPreviousStepIds = new List<string>(requiredPreviousSteps);
            EditorUtility.SetDirty(step);
            return step;
        }
    }
}
