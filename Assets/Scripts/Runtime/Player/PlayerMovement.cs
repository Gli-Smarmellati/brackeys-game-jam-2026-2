using UnityEngine;
namespace Runtime.Player
{
    [AddComponentMenu("Player/Movement Controller (Player)")]

    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private SpriteRenderer m_SpriteRenderer;
        [SerializeField] private Animator m_Animator;

        [Header("Settings")]
        [SerializeField] private float m_MoveSpeed = 5f;
        [SerializeField] private float m_smoothing = 2f;
        #endregion

        #region Private Variables
        private Rigidbody _rb;
        private Camera _camera;

        private Vector3 _movement;
        private float _targetRelAngle;
        private float _currentRelAngle;

        private static readonly int AnimProp_Speed = Animator.StringToHash("Speed");
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_Animator ??= GetComponentInChildren<Animator>();
            m_SpriteRenderer ??= GetComponentInChildren<SpriteRenderer>();
        }

        private void Awake()
        {
            if (_rb == null)
                _rb = GetComponent<Rigidbody>();

            if (!m_SpriteRenderer)
                m_SpriteRenderer = GetComponentInChildren<SpriteRenderer>();

            if (!m_Animator)
                m_Animator = GetComponentInChildren<Animator>();

            if (!m_SpriteRenderer)
                Debug.LogWarning("Sprite renderer not found");

            _camera = Camera.main;
            if (!_camera)
                Debug.LogWarning("Camera not found");
        }

        private void Start()
        {
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update()
        {
            var inputX = Input.GetAxisRaw("Horizontal");
            var inputZ = Input.GetAxisRaw("Vertical");

            _movement = MovementBasedOnCamera(inputX, inputZ);

            HandleSpriteBillboard();

            if (Mathf.Abs(inputX) > Mathf.Epsilon)
                m_SpriteRenderer.flipX = inputX < 0;

            if (m_Animator)
                m_Animator.SetFloat(AnimProp_Speed, _movement.magnitude);
        }

        private void FixedUpdate()
        {
            var targetVelocity = _movement * m_MoveSpeed;
            _rb.linearVelocity = new Vector3(targetVelocity.x, _rb.linearVelocity.y, targetVelocity.z);
        }
        #endregion

        #region Private Methods
        private Vector3 MovementBasedOnCamera(float hMove, float vMove)
        {
            if (!_camera)
                return Vector3.zero;

            var camTransform = _camera.transform;
            var forward = camTransform.forward;
            var right = camTransform.right;

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            var result = (forward * vMove + right * hMove).normalized;
            return result;
        }

        private void HandleSpriteBillboard()
        {
            if (!m_SpriteRenderer)
                return;

            if (!_camera)
                return;

            var camForward = _camera.transform.forward;
            camForward.y = 0f;
            if (camForward.sqrMagnitude < 0.0001f)
                camForward = Vector3.forward;
            else
                camForward.Normalize();

            if (_movement.sqrMagnitude > 0.001f)
            {
                var moveDir = _movement.normalized;
                var angle = Vector3.SignedAngle(camForward, moveDir, Vector3.up);

                var sector = Mathf.RoundToInt(angle / 45f);
                if (sector > 3) sector -= 8;
                if (sector < -4) sector += 8;

                switch (sector)
                {
                    case -1:
                    case 3:
                        _targetRelAngle = 45f;
                        break;
                    case 1:
                    case -3:
                        _targetRelAngle = -45f;
                        break;
                    default:
                        _targetRelAngle = 0f;
                        break;
                }
            }

            if (m_smoothing > 0f)
            {
                _currentRelAngle = Mathf.MoveTowardsAngle(_currentRelAngle, _targetRelAngle, m_smoothing * 180f * Time.deltaTime);
            }
            else
            {
                _currentRelAngle = _targetRelAngle;
            }

            var billboardRot = Quaternion.LookRotation(camForward, Vector3.up);
            var targetRotation = billboardRot * Quaternion.Euler(0f, _currentRelAngle, 0f);
            m_SpriteRenderer.transform.rotation = targetRotation;
        }
        #endregion
    }
}