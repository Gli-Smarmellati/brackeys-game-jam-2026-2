using UnityEngine;

namespace Runtime.Teleport
{
    [AddComponentMenu("Teleport/Waypoint")]
    public class Waypoint : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private string m_Id;
        #endregion

        #region Properties
        // leave the id blank and it just uses the object name
        public string Id => string.IsNullOrWhiteSpace(m_Id) ? name : m_Id;
        #endregion

        #region Behaviour Callbacks
        private void OnEnable() => WaypointRegistry.Register(this);

        private void OnDisable() => WaypointRegistry.Unregister(this);

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.3f);
            Gizmos.DrawRay(transform.position, transform.forward * 0.6f);
        }
#endif
        #endregion
    }
}