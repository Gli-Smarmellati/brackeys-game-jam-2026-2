using Izinspector.Runtime.Types;
// using Runtime.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.UI.Elements
{
    [AddComponentMenu("UI/Elements/Hint Fader (UI)")]
    [RequireComponent(typeof(CanvasGroup))]
    public class UiHintFader : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private CanvasGroup m_CanvasGroup;

        [Space]
        [SerializeField] private Transform m_Target;

        [Header("Settings")]
        [SerializeField] private Range m_Distance = new(1f, 3f);
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        protected override void OnValidate()
        {
            m_CanvasGroup = GetComponent<CanvasGroup>();
        }
#endif

        protected override void Start()
        {
            if (m_Target)
                return;

            // TODO - Relink GameManager for player's context
            // m_Target = GameManager.Singleton?.GetPlayer()?.transform;

            if (m_Target)
                return;

            Debug.LogWarning("UiHintFader: No target set nor found\nHint will be permanent", gameObject);
            Destroy(this);
        }

        private void Update()
        {
            if (!m_Target)
                return;

            var distance = Vector2.Distance(transform.position, m_Target.position);
            var rate = 1f - m_Distance.GetNormalized(distance);
            m_CanvasGroup.alpha = Mathf.Clamp01(rate);
        }
        #endregion
    }
}