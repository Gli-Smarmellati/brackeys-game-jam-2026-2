using Runtime.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Runtime.Doors
{
    [AddComponentMenu("Doors/Door")]
    public class Door : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Collider m_Blocker;
        [SerializeField] private Animator m_Animator;

        [Header("Settings")]
        [SerializeField] private string m_Id;
        [SerializeField] private bool m_StartOpen;

        [Space]
        public UnityEvent onOpened;
        public UnityEvent onClosed;
        #endregion

        #region Private Variables
        private static readonly int AnimProp_IsOpen = Animator.StringToHash("Is Open");

        private int _lastDay = -1;
        #endregion

        #region Properties
        public string Id => string.IsNullOrWhiteSpace(m_Id) ? name : m_Id;

        public bool IsOpen { get; private set; }
        #endregion

        #region Behaviour Callbacks
        private void OnValidate() => m_Animator ??= GetComponent<Animator>();

        private void Awake() => Apply(m_StartOpen);

        private void OnEnable() => DoorRegistry.Register(this);

        private void Update()
        {
            if (!MasterManager.Singleton || !MasterManager.Singleton.Time)
                return;

            int day = MasterManager.Singleton.Time.CurrentDay;

            if (day == _lastDay)
                return;

            _lastDay = day;
            Apply(m_StartOpen);
        }

        private void OnDisable() => DoorRegistry.Unregister(this);
        #endregion

        #region Public Methods
        public void SetOpen(bool open)
        {
            if (IsOpen == open)
                return;

            Apply(open);

            if (open)
                onOpened?.Invoke();
            else
                onClosed?.Invoke();
        }

        public void Toggle() => SetOpen(!IsOpen);
        #endregion

        #region Private Methods
        private void Apply(bool open)
        {
            IsOpen = open;

            if (m_Blocker)
                m_Blocker.enabled = !open;

            if (m_Animator)
                m_Animator.SetBool(AnimProp_IsOpen, open);
        }
        #endregion
    }
}