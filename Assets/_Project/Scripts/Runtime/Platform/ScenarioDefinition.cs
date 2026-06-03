using UnityEngine;

namespace Scentra.PanelesVR.Platform
{
    [CreateAssetMenu(menuName = "Scentra/Platform/Scenario")]
    public sealed class ScenarioDefinition : ScriptableObject
    {
        public string ScenarioId = "scenario";
        public string DisplayName = "Scenario";
        public XRIndustryDomain Domain = XRIndustryDomain.GenericIndustrial;
        public string ScenePath;
        public int RecommendedDurationMinutes = 15;
        public bool CertificationEligible = true;
    }
}
