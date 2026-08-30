using System.Collections;
using System.Globalization;
using Runtime.Core;
using Runtime.UI.Feedbacks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.UI.Elements
{
    [AddComponentMenu("UI/Elements/Time HUD (UI)")]
    public class UiTimeHUD : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private TMP_Text m_TimeText;
        [SerializeField] private UiSimpleFeedbackBase m_Feedback;

        [Header("Settings")]
        [SerializeField, Range(0, 24f)] private float m_StartingTime = 21.5f;
        [SerializeField] private bool m_CountdownMode = true;
        #endregion

        #region Private Variables
        private float _currentTime;
        private int _currentDay;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        protected override void OnValidate() => m_Feedback ??= GetComponent<UiSimpleFeedbackBase>();
#endif

        protected override void Awake() => _currentTime = m_StartingTime;

        protected override void OnEnable()
        {
            if (!Application.isPlaying)
                return;

            StartCoroutine(WaitAndSubToMasterManagerCO());
        }

        protected override void OnDisable()
        {
            StopAllCoroutines();

            if (!Application.isPlaying)
                return;

            if (!MasterManager.Singleton)
                return;

            MasterManager.Singleton.Time.OnActionsConsumed += OnActionsConsumed;
            MasterManager.Singleton.Time.OnDayChanged += OnDayChanged;
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        private IEnumerator WaitAndSubToMasterManagerCO()
        {
            while (!MasterManager.Singleton)
                yield return null;

            MasterManager.Singleton.Time.OnActionsConsumed += OnActionsConsumed;
            MasterManager.Singleton.Time.OnDayChanged += OnDayChanged;
        }

        private void RefreshTimeText()
        {
            var time = System.DateTime.MinValue.Add(System.TimeSpan.FromHours(_currentTime));
            m_TimeText.text = $"{time:hh:mm tt} - {(m_CountdownMode ? RemainingDays(_currentDay) : AddOrdinal(_currentDay) + " Day")}";
        }

        public static string AddOrdinal(int num)
        {
            if( num <= 0 ) return num.ToString();

            switch(num % 100)
            {
                case 11:
                case 12:
                case 13:
                    return num + "th";
            }

            switch(num % 10)
            {
                case 1:
                    return num + "st";
                case 2:
                    return num + "nd";
                case 3:
                    return num + "rd";
                default:
                    return num + "th";
            }
        }

        public static string RemainingDays(int num) => num > 1 ? $"{num} Days Left" : $"{num} Day Left";
        #endregion

        #region Event Methods
        private void OnActionsConsumed(int prevActions, int currentActions, string actionDetail)
        {
            var deltaActions = prevActions - currentActions;
            _currentTime += deltaActions * .5f;
            m_Feedback.PlayFeedback();
            RefreshTimeText();
        }

        private void OnDayChanged(int totalDays, int currentDay, string actionDetail)
        {
            _currentTime = m_StartingTime;
            _currentDay = m_CountdownMode ? (totalDays - currentDay) : currentDay;
            RefreshTimeText();
        }
        #endregion
    }
}