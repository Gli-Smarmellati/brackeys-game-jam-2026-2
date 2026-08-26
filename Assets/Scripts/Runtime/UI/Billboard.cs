using UnityEngine;

namespace Runtime.UI
{
    [ExecuteAlways]
    public class Billboard : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera _camera;

        private Transform _cameraTransform;

        private void Awake()
        {
            if (_camera == null)
                _camera = Camera.main;

            if (_camera == null)
                Debug.LogWarning($"[Billboard] Main Camera not found for {gameObject.name}.");
            else
                _cameraTransform = _camera.transform;
        }

        private void LateUpdate()
        {
            if (_cameraTransform == null)
            {
                if (Camera.main != null)
                {
                    _camera = Camera.main;
                    _cameraTransform = _camera.transform;
                }
                else
                {
                    return;
                }
            }

            transform.rotation = _cameraTransform.rotation;
        }
    }
}