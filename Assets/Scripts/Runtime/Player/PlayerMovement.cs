using System;
using UnityEngine;
namespace Runtime.Player
{
    [AddComponentMenu("Player/Movement Controller (Player)")]

    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private float _moveSpeed = 5f;

        [Header("Components")]
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Animator _animator;

        private Rigidbody _rb;
        private Vector3 _movement;
        private Camera _camera;

        void Awake()
        {
            if (_rb == null)
                _rb = GetComponent<Rigidbody>();

            if (_spriteRenderer == null)
                _spriteRenderer = GetComponent<SpriteRenderer>();

            if (_animator == null)
                _animator = GetComponent<Animator>();

            if (_spriteRenderer == null) Debug.LogWarning("Sprite renderer not found");

            _camera = Camera.main;
            if (_camera == null) Debug.LogWarning("Camera not found");
        }

        private void Start()
        {
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        void Update()
        {
            float inputX = Input.GetAxisRaw("Horizontal");
            float inputZ = Input.GetAxisRaw("Vertical");

            _movement = MovementBasedOnCamera(inputX, inputZ);

            if (inputX != 0 && _spriteRenderer != null)
            {
                _spriteRenderer.flipX = inputX < 0;
            }

            if (_animator != null)
            {
                _animator.SetFloat("speed", _movement.magnitude);
            }
        }

        void FixedUpdate()
        {
            Vector3 targetVelocity = _movement * _moveSpeed;
            _rb.linearVelocity = new Vector3(targetVelocity.x, _rb.linearVelocity.y, targetVelocity.z);
        }

        private Vector3 MovementBasedOnCamera(float hMove, float vMove)
        {
            Vector3 result;
            
            Transform camTransform = _camera.transform;
            Vector3 forward = camTransform.forward;
            Vector3 right = camTransform.right;

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            result = (forward * vMove + right * hMove).normalized;

            return result;
        }
    }
}