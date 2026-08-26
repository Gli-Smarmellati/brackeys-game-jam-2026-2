using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using Runtime.Interaction;

namespace Runtime.Dialogues
{
    [RequireComponent(typeof(CanvasGroup))]
    public class NPCDialogueBubble : MonoBehaviour
    {
        [Header("Distance & Visibility Settings")]
        [SerializeField] private float m_ShowDistance = 4f;
        [SerializeField] private float m_FadeSpeed = 5f;
        [SerializeField] private Transform m_PlayerTransform;
        [SerializeField] private NpcInteractable m_NpcInteractable;

        [Header("Scale Animation (On Enter Only)")]
        [SerializeField] private float m_ScaleAnimDuration = 0.25f;

        [Header("Idle Attention Bounce & Color Settings")]
        [SerializeField] private Graphic m_TargetGraphic;
        [SerializeField] private Color m_DarkenedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
        [SerializeField] private float m_BounceDelay = 2f;
        [SerializeField] private float m_BounceSpeed = 2f;
        [SerializeField] private float m_BounceHeight = 12f;
        [SerializeField] private KeyCode m_InteractKey = KeyCode.E;

        private CanvasGroup _canvasGroup;
        private float _targetAlpha = 0f;

        private Vector3 _initialScale;
        private Vector3 _initialLocalPosition;
        private Color _originalColor;

        private bool _wasInRange = false;
        private bool _hasInteracted = false;
        private Coroutine _scaleCoroutine;
        private float _timeInRange = 0f;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            _initialScale = transform.localScale;
            _initialLocalPosition = transform.localPosition;

            InitializeGraphic();

            if (m_NpcInteractable == null)
                m_NpcInteractable = GetComponentInParent<NpcInteractable>();
        }

        private void Start()
        {
            FindPlayerReference();
            SetImmediateVisibility(false);
        }

        private void Update()
        {
            if (m_PlayerTransform == null) return;

            bool isPlayerInRange = CheckPlayerInRange();

            HandleRangeTransition(isPlayerInRange);
            HandleInteractionInput(isPlayerInRange);
            UpdateAlpha(isPlayerInRange);
            HandleBounceAndColor(isPlayerInRange);
        }

        private void InitializeGraphic()
        {
            if (m_TargetGraphic == null)
                m_TargetGraphic = GetComponentInChildren<Graphic>();

            if (m_TargetGraphic != null)
                _originalColor = m_TargetGraphic.color;
        }

        private void FindPlayerReference()
        {
            if (m_PlayerTransform != null) return;

            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
                m_PlayerTransform = player.transform;
            else if (Camera.main != null)
                m_PlayerTransform = Camera.main.transform;
        }

        private bool CheckPlayerInRange()
        {
            float distance = Vector3.Distance(transform.position, m_PlayerTransform.position);
            bool canInteract = m_NpcInteractable == null || m_NpcInteractable.CanInteract;
            return canInteract && distance <= m_ShowDistance;
        }

        private void HandleRangeTransition(bool isPlayerInRange)
        {
            if (isPlayerInRange && !_wasInRange)
            {
                _wasInRange = true;
                _timeInRange = 0f;
                _hasInteracted = false;

                StartScaleAnimation();
            }
            else if (!isPlayerInRange && _wasInRange)
            {
                _wasInRange = false;
                _timeInRange = 0f;
                _hasInteracted = false;

                StopScaleAnimation();
                transform.localScale = Vector3.zero;
                ResetTransformAndColor(m_DarkenedColor);
            }
        }

        private void HandleInteractionInput(bool isPlayerInRange)
        {
            if (isPlayerInRange && !_hasInteracted && Input.GetKeyDown(m_InteractKey))
            {
                _hasInteracted = true;
                ResetTransformAndColor(_originalColor);
            }
        }

        private void UpdateAlpha(bool isPlayerInRange)
        {
            _targetAlpha = isPlayerInRange ? 1f : 0f;
            _canvasGroup.alpha = Mathf.MoveTowards(_canvasGroup.alpha, _targetAlpha, m_FadeSpeed * Time.deltaTime);
            _canvasGroup.blocksRaycasts = _canvasGroup.alpha > 0.01f;
        }

        private void HandleBounceAndColor(bool isPlayerInRange)
        {
            if (!isPlayerInRange || _hasInteracted)
            {
                Color targetColor = _hasInteracted ? _originalColor : m_DarkenedColor;
                ResetTransformAndColor(targetColor);
                return;
            }

            _timeInRange += Time.deltaTime;

            if (_timeInRange >= m_BounceDelay)
            {
                float bounceT = Mathf.PingPong((_timeInRange - m_BounceDelay) * m_BounceSpeed, 1f);
                float bounceOffset = bounceT * m_BounceHeight;

                transform.localPosition = _initialLocalPosition + new Vector3(0f, bounceOffset, 0f);
                SetGraphicColor(Color.Lerp(m_DarkenedColor, _originalColor, bounceT));
            }
            else
            {
                ResetTransformAndColor(m_DarkenedColor);
            }
        }

        private void StartScaleAnimation()
        {
            StopScaleAnimation();
            _scaleCoroutine = StartCoroutine(ScaleInRoutine());
        }

        private void StopScaleAnimation()
        {
            if (_scaleCoroutine != null)
            {
                StopCoroutine(_scaleCoroutine);
                _scaleCoroutine = null;
            }
        }

        private IEnumerator ScaleInRoutine()
        {
            float elapsed = 0f;
            transform.localScale = Vector3.zero;
            SetGraphicColor(m_DarkenedColor);

            while (elapsed < m_ScaleAnimDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / m_ScaleAnimDuration;
                float curveVal = Mathf.Sin(t * Mathf.PI * 0.5f);
                transform.localScale = Vector3.Lerp(Vector3.zero, _initialScale, curveVal);
                yield return null;
            }

            transform.localScale = _initialScale;
            SetGraphicColor(m_DarkenedColor);
            _scaleCoroutine = null;
        }

        private void SetImmediateVisibility(bool isVisible)
        {
            StopScaleAnimation();

            _targetAlpha = isVisible ? 1f : 0f;
            _canvasGroup.alpha = _targetAlpha;
            _canvasGroup.blocksRaycasts = isVisible;
            transform.localScale = isVisible ? _initialScale : Vector3.zero;

            ResetTransformAndColor(m_DarkenedColor);

            _wasInRange = isVisible;
            _timeInRange = 0f;
            _hasInteracted = false;
        }

        private void ResetTransformAndColor(Color color)
        {
            transform.localPosition = _initialLocalPosition;
            SetGraphicColor(color);
        }

        private void SetGraphicColor(Color color)
        {
            if (m_TargetGraphic != null)
            {
                m_TargetGraphic.color = color;
            }
        }
    }
}