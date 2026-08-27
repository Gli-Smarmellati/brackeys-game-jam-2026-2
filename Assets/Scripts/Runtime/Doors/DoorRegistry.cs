using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Runtime.Doors
{
    // cutscenes and dialogue nodes can reach a door without scene reference
    [PublicAPI]
    public static class DoorRegistry
    {
        #region Private Variables
        private static readonly Dictionary<string, Door> _doors = new();
        #endregion

        #region Public Methods
        public static void Register(Door door)
        {
            if (!door)
                return;

            if (_doors.TryGetValue(door.Id, out Door existing) && existing != door)
            {
                Debug.LogWarning($"Door id '{door.Id}' is already taken by {existing.name}");
                return;
            }

            _doors[door.Id] = door;
        }

        public static void Unregister(Door door)
        {
            if (!door)
                return;

            if (_doors.TryGetValue(door.Id, out Door existing) && existing == door)
                _doors.Remove(door.Id);
        }

        public static bool TryGet(string id, out Door door)
        {
            door = null;

            if (string.IsNullOrWhiteSpace(id))
                return false;

            return _doors.TryGetValue(id, out door) && door;
        }

        public static IEnumerable<string> GetIds() => _doors.Keys;
        #endregion
    }
}