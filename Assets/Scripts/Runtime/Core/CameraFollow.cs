using UnityEngine;
using Unity.Cinemachine;
namespace Runtime.Player
{
    [AddComponentMenu("Core/Camera Movement Controller")]
    public class CameraFollow : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private CinemachineCamera _cinemachineCamera;
        [SerializeField] private Transform _target;

        private void Awake()
        {
            if (_cinemachineCamera == null)
                _cinemachineCamera = GetComponent<CinemachineCamera>();

            if (_target == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player != null) _target = player.transform;
            }

            if (_cinemachineCamera != null && _target != null)
            {
                _cinemachineCamera.Target.TrackingTarget = _target;
            }
        }
    }
}