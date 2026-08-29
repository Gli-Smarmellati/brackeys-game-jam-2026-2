using JetBrains.Annotations;
using UnityEngine;

namespace Runtime.Teleport
{
    // takes any transform, doesn't care if it's the player or an npc
    [PublicAPI]
    public static class Teleporter
    {
        #region Public Methods
        public static bool TryTeleport(Transform target, string waypointId, bool matchRotation = false)
        {
            if (!target)
                return false;

            if (!WaypointRegistry.TryGet(waypointId, out var waypoint))
            {
                Debug.LogWarning($"No waypoint found with id '{waypointId}'\n", target);
                return false;
            }

            target.position = waypoint.transform.position;

            if (matchRotation)
                target.rotation = waypoint.transform.rotation;

            // otherwise they keep whatever speed they had before
            if (target.TryGetComponent(out Rigidbody body))
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;

                if (matchRotation)
                    body.MoveRotation(waypoint.transform.rotation);
                body.MovePosition(waypoint.transform.position);
            }

            return true;
        }

        public static bool TryTeleport(GameObject target, string waypointId, bool matchRotation = false) =>
            target && TryTeleport(target.transform, waypointId, matchRotation);
        #endregion
    }
}