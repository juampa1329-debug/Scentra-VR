using System.Collections.Generic;
using UnityEngine;

namespace Scentra.PanelesVR.Analytics
{
    [CreateAssetMenu(menuName = "Scentra/Analytics/Analytics Schema")]
    public sealed class AnalyticsSchemaDefinition : ScriptableObject
    {
        public string SchemaId;
        public List<string> TrackedEventTypes = new();
        public List<string> TrackedMetricNames = new();
    }
}
