using Unity.Cinemachine;
using UnityEngine;

namespace Runtime.Cameras
{
    [AddComponentMenu("Cameras/Room Camera")]
    [RequireComponent(typeof(Collider))]
    public class RoomCamera : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private CinemachineCamera m_Camera;

        [Header("Settings")]
        [SerializeField] private string m_PlayerTag = "Player";
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            // trigger only, shouldn't block anything
            if (TryGetComponent(out Collider col))
                col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            Debug.Log($"{name} entered by {other.name}");

            if (!other.CompareTag(m_PlayerTag))
                return;


            RoomCameraManager.SetActiveCamera(m_Camera);
        }
        #endregion
    }
}