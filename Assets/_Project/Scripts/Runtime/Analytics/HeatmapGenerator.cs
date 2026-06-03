using System.Collections.Generic;
using Scentra.PanelesVR.Events;
using UnityEngine;

namespace Scentra.PanelesVR.Analytics
{
    public sealed class HeatmapGenerator
    {
        private readonly Dictionary<string, int> _cells = new();

        public IReadOnlyDictionary<string, int> Cells => _cells;

        public void Record(ISimulationEvent evt)
        {
            if (!TryResolvePosition(evt, out var position))
                return;

            var key = CellKey(position);
            _cells[key] = _cells.TryGetValue(key, out var count) ? count + 1 : 1;
        }

        private static bool TryResolvePosition(ISimulationEvent evt, out Vector3 position)
        {
            position = Vector3.zero;

            if (evt.Metadata.TryGetValue("position", out var positionText))
                return TryParseVector(positionText, out position);

            var target = GameObject.Find(evt.ObjectId);
            if (target == null)
                return false;

            position = target.transform.position;
            return true;
        }

        private static bool TryParseVector(string text, out Vector3 vector)
        {
            vector = Vector3.zero;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            var parts = text.Split(',');
            if (parts.Length != 3)
                return false;

            if (!float.TryParse(parts[0], out var x) ||
                !float.TryParse(parts[1], out var y) ||
                !float.TryParse(parts[2], out var z))
                return false;

            vector = new Vector3(x, y, z);
            return true;
        }

        private static string CellKey(Vector3 position)
        {
            var x = Mathf.RoundToInt(position.x / 0.5f);
            var z = Mathf.RoundToInt(position.z / 0.5f);
            return $"{x}:{z}";
        }
    }
}
