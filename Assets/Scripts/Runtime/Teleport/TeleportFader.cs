using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

namespace Runtime.Teleport
{
    [AddComponentMenu("Teleport/Teleport Fader")]
    public class TeleportFader : MonoBehaviour
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private float m_FadeDuration = 0.25f;
        #endregion

        #region Private Variables
        private static TeleportFader _instance;
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            if (_instance && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
        }

        private void OnDestroy()
        {
            if (_instance == this)
                _instance = null;
        }
        #endregion

        #region Public Methods
        [PublicAPI]
        public static void Teleport(Transform target, string waypointId, bool matchRotation = true)
        {
            // no fader in the scene, just snap
            if (!_instance)
            {
                Teleporter.TryTeleport(target, waypointId, matchRotation);
                return;
            }

            _instance.StartCoroutine(_instance.FadeTeleport(target, waypointId, matchRotation));
        }
        #endregion

        #region Private Methods
        private IEnumerator FadeTeleport(Transform target, string waypointId, bool matchRotation)
        {
            if (!target)
                yield break;

            var renderers = target.GetComponentsInChildren<SpriteRenderer>();

            yield return Fade(renderers, 1f, 0f);

            Teleporter.TryTeleport(target, waypointId, matchRotation);

            yield return Fade(renderers, 0f, 1f);
        }

        private IEnumerator Fade(SpriteRenderer[] renderers, float from, float to)
        {
            var elapsed = 0f;

            while (elapsed < m_FadeDuration)
            {
                elapsed += Time.deltaTime;
                var alpha = Mathf.Lerp(from, to, elapsed / m_FadeDuration);

                foreach (var renderer in renderers)
                {
                    if (!renderer)
                        continue;

                    var color = renderer.color;
                    color.a = alpha;
                    renderer.color = color;
                }

                yield return null;
            }

            foreach (var renderer in renderers)
            {
                if (!renderer)
                    continue;

                var color = renderer.color;
                color.a = to;
                renderer.color = color;
            }
        }
        #endregion
    }
}