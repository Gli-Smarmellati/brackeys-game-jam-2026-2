using System.Collections;
using Izinspector.Runtime.PropertyAttributes.Filters;
using Runtime.Cameras;
using Runtime.Teleport;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace Runtime.Player
{
    public enum PathfindingState {
        Started = 0,
        InProgress = 1,
        Completed = 2,
        Failed = -1
    }
    public delegate void PathfindingStateChangeEventHandler(PathfindingState state);

    [AddComponentMenu("Player/Movement Controller (Player)")]
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMovement : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private SpriteRenderer m_SpriteRenderer;
        [SerializeField] private Animator m_Animator;

        [Header("Settings")]
        [SerializeField] private InputActionAsset m_Inputs;

        [Space]
        [SerializeField] private float m_MoveSpeed = 5f;
        [SerializeField] private float m_Smoothing = 2f;

        [Space]
        [SerializeField] private bool m_FallbackToProxyLocation;
        [SerializeField, Min(0.01f)] private float m_nodeReachingThreshold = 0.15f;

        public event PathfindingStateChangeEventHandler OnPathfindingStateChange;
        #endregion

        #region Private Variables
        private Rigidbody _rb;
        private Camera _camera;

        private InputAction _moveInputAction;

        private Vector3 _lastMovement;
        private float _blendTime;

        private Vector2 _moveInput;
        private Vector3 _movement;
        private float _targetRelAngle;
        private float _currentRelAngle;
        private float _animatedAngle;

        private NavMeshPath _path;
        private Coroutine _pathfindingCoroutine;

        private static readonly int AnimProp_Speed = Animator.StringToHash("Speed");
        private static readonly int AnimProp_Angle = Animator.StringToHash("Angle");
        #endregion

        #region Properties
        public bool AllowManualMovement { get; set; } = true;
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

            _moveInputAction = m_Inputs.FindActionMap("Player").FindAction("Move");
        }

        private void OnEnable()
        {
            RoomCameraManager.OnCameraChanging += OnCameraChanging;

            _moveInputAction.started += OnMoveInput;
            _moveInputAction.performed += OnMoveInput;
            _moveInputAction.canceled += OnMoveInput;
            _moveInputAction.Enable();
        }

        private void Start()
        {
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void Update()
        {
            var inputX = _moveInput.x;
            var inputZ = _moveInput.y;

            if (_pathfindingCoroutine == null && _path == null)
            {
                _blendTime = Mathf.Clamp01(_blendTime - Time.deltaTime);
                var movement = MovementBasedOnCamera(inputX, inputZ);
                _movement = Vector3.Lerp(movement, _lastMovement, _blendTime);
            }

            HandleSpriteBillboard();

            if (Mathf.Abs(inputX) > Mathf.Epsilon)
                m_SpriteRenderer.flipX = inputX < 0;

            if (!m_Animator)
                return;

            m_Animator.SetFloat(AnimProp_Speed, _movement.magnitude);
            m_Animator.SetFloat(AnimProp_Angle, _animatedAngle);
        }

        private void FixedUpdate()
        {
            var targetVelocity = _movement * m_MoveSpeed;
            _rb.linearVelocity = new Vector3(targetVelocity.x, _rb.linearVelocity.y, targetVelocity.z);
        }

        private void OnDrawGizmos()
        {
            if (_path == null)
                return;

            Gizmos.color = Color.red;
            Gizmos.DrawLineStrip(_path.corners, false);
            Gizmos.color = Color.white;

#if UNITY_EDITOR
            for (var i = 0; i < _path.corners.Length; i++)
            {
                var pathCorner = _path.corners[i];
                UnityEditor.Handles.Label(pathCorner + Vector3.up * 0.25f, i.ToString());
            }
#endif
        }

        private void OnDisable()
        {
            RoomCameraManager.OnCameraChanging -= OnCameraChanging;

            _moveInputAction.started -= OnMoveInput;
            _moveInputAction.performed -= OnMoveInput;
            _moveInputAction.canceled -= OnMoveInput;
            _moveInputAction.Disable();
        }
        #endregion

        #region Public Methods
#if UNITY_EDITOR
        [Button("Move")]
        private void Move() => TryMoveTo(null, null);
#endif

        public bool TryMoveTo(string destinationId, System.Action destinationReachCallback)
        {
            if (_pathfindingCoroutine != null)
            {
                Debug.LogWarning("Pathfinding already in progress\n", this);
                return false;
            }

            if (!WaypointRegistry.TryGet(destinationId, out var waypoint) && !m_FallbackToProxyLocation)
            {
                Debug.LogWarning($"Failed to find destination '{destinationId}'\n", this);
                return false;
            }

            var pos = waypoint.transform.position;
            _path = new();
            if (!NavMesh.CalculatePath(transform.position, pos, NavMesh.AllAreas, _path))
            {
                _path = null;
                Debug.LogWarning("Failed to calculate path\n", this);
                return false;
            }

            _pathfindingCoroutine = StartCoroutine(PathfindingCO(destinationReachCallback));
            return true;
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
                EvaluateAnimatedAngle(angle);

                var sector = Mathf.RoundToInt(angle / 45f);
                if (sector > 3) sector -= 8;
                if (sector < -4) sector += 8;

                switch (sector)
                {
                    case -1:
                    case 3:
                        _targetRelAngle = -45f;
                        break;
                    case 1:
                    case -3:
                        _targetRelAngle = 45f;
                        break;
                    default:
                        _targetRelAngle = 0f;
                        break;
                }
            }

            if (m_Smoothing > 0f)
                _currentRelAngle = Mathf.MoveTowardsAngle(_currentRelAngle, _targetRelAngle, m_Smoothing * 180f * Time.deltaTime);
            else
                _currentRelAngle = _targetRelAngle;

            var billboardRot = Quaternion.LookRotation(camForward, Vector3.up);
            var targetRotation = billboardRot * Quaternion.Euler(0f, _currentRelAngle, 0f);
            m_SpriteRenderer.transform.rotation = targetRotation;
        }

        private void EvaluateAnimatedAngle(float angle)
        {
            var absAngle = Mathf.Abs(angle);
            switch (absAngle)
            {
                case < 80f:
                    _animatedAngle = 180f;
                    break;
                case > 100f:
                    _animatedAngle = 0f;
                    break;
                default:
                    _animatedAngle = 90f;
                    break;
            }
        }

        private IEnumerator PathfindingCO(System.Action destinationReachedCallback)
        {
            _moveInputAction.Disable();
            OnPathfindingStateChange?.Invoke(PathfindingState.Started);
            yield return null;

            OnPathfindingStateChange?.Invoke(PathfindingState.InProgress);
            var prevDist = Mathf.Infinity;

            for (var i = 0; i < _path.corners.Length; i++)
            {
                var corner = _path.corners[i];
                var pos = transform.position;

                var dist = Vector3.Distance(pos, corner);
                while (dist > m_nodeReachingThreshold || _moveInput.sqrMagnitude < 0.01f)
                {
                    pos = transform.position;
                    var dir = corner - pos;
                    dir.y = 0f;
                    dir.Normalize();

                    _movement = dir;
                    Debug.DrawRay(transform.position + Vector3.up * .1f, _movement, Color.cyan, Time.deltaTime);

                    // The movement will continue automatically from FixedUpdate
                    yield return null;

                    pos = transform.position;
                    dist = Vector3.Distance(pos, corner);
                    if (dist >= prevDist)
                        break;

                    prevDist = dist;
                }

                prevDist = Mathf.Infinity;
                yield return null;
            }

            _movement = Vector3.zero;

            _path = null;
            _pathfindingCoroutine = null;

            _moveInputAction.Enable();

            destinationReachedCallback?.Invoke();
            OnPathfindingStateChange?.Invoke(PathfindingState.Completed);
        }
        #endregion

        #region Event Methods
        private void OnCameraChanging(CinemachineCamera _)
        {
            _lastMovement = _movement;
            _blendTime = 1f;
        }

        private void OnMoveInput(InputAction.CallbackContext context)
        {
            if (!AllowManualMovement)
            {
                _moveInput = Vector2.zero;
                return;
            }

            _moveInput = context.ReadValue<Vector2>();
        }
        #endregion
    }
}