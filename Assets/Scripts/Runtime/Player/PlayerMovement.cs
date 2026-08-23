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

        void Awake()
        {
            if (_rb == null)
                _rb = GetComponent<Rigidbody>();

            if (_spriteRenderer == null)
                _spriteRenderer = GetComponent<SpriteRenderer>();

            if (_animator == null)
                _animator = GetComponent<Animator>();

            if (_spriteRenderer == null) ;
        }

        private void Start()
        {
            _rb.freezeRotation = true;
        }

        void Update()
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveZ = Input.GetAxisRaw("Vertical");

            _movement = new Vector3(moveX, 0f, moveZ).normalized;

            if (moveX != 0 && _spriteRenderer != null)
            {
                _spriteRenderer.flipX = moveX < 0;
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
    }
}