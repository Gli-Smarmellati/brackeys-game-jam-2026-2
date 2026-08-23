using UnityEngine;
namespace Runtime.Player
{

    public class CameraFollow : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private Transform _target;

        [SerializeField] private Vector3 _offset = new Vector3(-10f, 10f, -10f);

        [SerializeField] private float smoothTime = 0.2f;

        private Vector3 _currentVelocity;

        private void Awake()
        {
            if (_target == null)
            {
                GameObject player = GameObject.FindWithTag("Player");
                if (player != null)
                    _target = player.transform;
            }
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            Vector3 targetPosition = _target.position + _offset;

            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _currentVelocity, smoothTime);
        }
    }
}