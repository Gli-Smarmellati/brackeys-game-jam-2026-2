using JetBrains.Annotations;
using UnityEngine;

namespace Runtime.Teleport
{
    // takes any transform, doesn't care if it's the player or an npc
    [PublicAPI]
    public static class Teleporter
    {
        #region Public Methods
        public static bool TryTeleport(Transform target, string waypointId, bool matchRotation = true)
        {
            if (!target)
                return false;

            if (!WaypointRegistry.TryGet(waypointId, out var waypoint))
            {
                Debug.LogWarning($"No waypoint found with id '{waypointId}'\n", target);
                return false;
            }

            // character controller overwrites position changes, so switch it off for the move
            var hadController = target.TryGetComponent(out CharacterController controller) && controller.enabled;

            if (hadController)
                controller.enabled = false;

            target.position = waypoint.transform.position;

            if (matchRotation)
                target.rotation = waypoint.transform.rotation;

            if (hadController)
                controller.enabled = true;

            // otherwise they keep whatever speed they had before
            if (target.TryGetComponent(out Rigidbody body))
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            return true;
        }

        public static bool TryTeleport(GameObject target, string waypointId, bool matchRotation = true) =>
            target && TryTeleport(target.transform, waypointId, matchRotation);
        #endregion
    }
}