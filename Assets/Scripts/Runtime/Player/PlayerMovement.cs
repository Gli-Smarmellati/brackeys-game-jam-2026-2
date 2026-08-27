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
        #endregion

        #region Private Variables
        private Rigidbody _rb;
        private Camera _camera;

        private Vector3 _movement;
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

            HandleSpriteBillboard(inputX);

            // m_Animator?.SetFloat("speed", _movement.magnitude);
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

        private void HandleSpriteBillboard(float inputX)
        {
            if (!m_SpriteRenderer)
                return;

            /*if (inputX != 0)
                m_SpriteRenderer.flipX = inputX >= 0;*/

            if (_movement.sqrMagnitude < 0.001f)
                return;

            var billboardDir = _camera.transform.position - transform.position;
            billboardDir.y = 0f;
            billboardDir.Normalize();

            var camDir = _camera.transform.forward;
            camDir.y = 0f;
            camDir.Normalize();

            var moveDir = _movement.normalized;
            var angle = Vector3.SignedAngle(camDir, moveDir, Vector3.up);
            var dot = Vector3.Dot(moveDir, camDir);
            var steppedAngle = Mathf.RoundToInt(angle / 45f) * 45f;
            if (Mathf.Abs(Mathf.Abs(steppedAngle) - 90) < 5f)
                steppedAngle = 0f;
            else if (Mathf.Abs(steppedAngle) > 175f)
                steppedAngle = 0f;

            var dir = Quaternion.AngleAxis(steppedAngle, Vector3.up * dot) * camDir;
            Debug.DrawRay(transform.position, dir, Color.red, Time.deltaTime);

            m_SpriteRenderer.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }
        #endregion
    }
}