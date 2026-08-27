using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Runtime.Teleport
{
    // static so nothing needs a scene reference to find a waypoint
    [PublicAPI]
    public static class WaypointRegistry
    {
        #region Private Variables
        private static readonly Dictionary<string, Waypoint> _waypoints = new();
        #endregion

        #region Public Methods
        public static void Register(Waypoint waypoint)
        {
            if (!waypoint)
                return;

            if (_waypoints.TryGetValue(waypoint.Id, out var existing) && existing != waypoint)
            {
                Debug.LogWarning($"Waypoint id '{waypoint.Id}' is already taken by {existing.name}\n", waypoint);
                return;
            }

            _waypoints[waypoint.Id] = waypoint;
        }

        public static void Unregister(Waypoint waypoint)
        {
            if (!waypoint)
                return;

            // only clear it if this is still the one registered
            if (_waypoints.TryGetValue(waypoint.Id, out var existing) && existing == waypoint)
                _waypoints.Remove(waypoint.Id);
        }

        public static bool TryGet(string id, out Waypoint waypoint)
        {
            waypoint = null;

            if (string.IsNullOrWhiteSpace(id))
                return false;

            return _waypoints.TryGetValue(id, out waypoint) && waypoint;
        }

        public static IEnumerable<string> GetIds() => _waypoints.Keys;
        #endregion
    }
}