using System.Collections;
using UnityEngine;

namespace Runtime.Teleport
{
    public enum TeleportState
    {
        Started = 0,
        Moved = 1,
        Completed = 2,
        Failed = -1
    }

    public delegate void TeleportStateChangeEventHandler(TeleportState state);

    [AddComponentMenu("Teleport/Teleportable")]
    public class Teleportable : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private SpriteRenderer m_SpriteRenderer;

        [Header("Settings")]
        [SerializeField] private float m_FadeDuration = 0.25f;

        public event TeleportStateChangeEventHandler OnTeleportStateChange;
        #endregion

        #region Private Variables
        private Coroutine _teleportCoroutine;
        #endregion

        #region Properties
        public bool IsTeleporting => _teleportCoroutine != null;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_SpriteRenderer ??= GetComponentInChildren<SpriteRenderer>();
        }

        private void Awake()
        {
            if (!m_SpriteRenderer)
                m_SpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        #endregion

        #region Public Methods
        // same shape as PlayerMovement.TryMoveTo so the nodes can just pass a callback
        public bool TryTeleportTo(string waypointId, System.Action teleportFinishedCallback, bool useRotation = false)
        {
            if (IsTeleporting)
            {
                Debug.LogWarning("Teleport already in progress\n", this);
                return false;
            }

            if (!WaypointRegistry.TryGet(waypointId, out _))
            {
                Debug.LogWarning($"No waypoint found with id '{waypointId}'\n", this);
                OnTeleportStateChange?.Invoke(TeleportState.Failed);
                return false;
            }

            _teleportCoroutine = StartCoroutine(TeleportCO(waypointId, useRotation, teleportFinishedCallback));
            return true;
        }

        public void Teleport(string waypointId, bool useRotation = false) => TryTeleportTo(waypointId, null, useRotation);

        public void Instaport(string waypointId, bool useRotation = false)
        {
            if (!WaypointRegistry.TryGet(waypointId, out _))
            {
                Debug.LogWarning($"No waypoint found with id '{waypointId}'\n", this);
                OnTeleportStateChange?.Invoke(TeleportState.Failed);
                return;
            }

            OnTeleportStateChange?.Invoke(TeleportState.Started);

            Teleporter.TryTeleport(transform, waypointId, useRotation);
            OnTeleportStateChange?.Invoke(TeleportState.Moved);
        }
        #endregion

        #region Private Methods
        private IEnumerator TeleportCO(string waypointId, bool useRotation, System.Action teleportFinishedCallback)
        {
            OnTeleportStateChange?.Invoke(TeleportState.Started);

            yield return Fade(1f, 0f);

            Teleporter.TryTeleport(transform, waypointId, useRotation);
            OnTeleportStateChange?.Invoke(TeleportState.Moved);

            yield return Fade(0f, 1f);

            _teleportCoroutine = null;

            teleportFinishedCallback?.Invoke();
            OnTeleportStateChange?.Invoke(TeleportState.Completed);
        }

        private IEnumerator Fade(float from, float to)
        {
            if (!m_SpriteRenderer)
                yield break;

            var elapsed = 0f;

            while (elapsed < m_FadeDuration)
            {
                elapsed += Time.deltaTime;
                SetAlpha(Mathf.Lerp(from, to, elapsed / m_FadeDuration));
                yield return null;
            }

            SetAlpha(to);
        }

        private void SetAlpha(float alpha)
        {
            var color = m_SpriteRenderer.color;
            color.a = alpha;
            m_SpriteRenderer.color = color;
        }
        #endregion
    }
}