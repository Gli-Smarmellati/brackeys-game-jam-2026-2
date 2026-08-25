using System.Collections;
using Runtime.UI.Notifications;
using UnityEngine;

namespace Runtime.Nights
{
    public delegate void NightEventHandler(int night);

    [AddComponentMenu("Nights/Night Manager")]
    public class NightManager : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private TimeManager m_timeManager;
        [SerializeField] private DeathResolver m_deathResolver;

        [Header("Settings")]
        [SerializeField] private NightDefinitionSO[] m_nights;
        [SerializeField] private float m_beatDelay = 3.5f;

        public event NightEventHandler OnNightStarted;
        public event NightEventHandler OnNightEnded;
        #endregion

        #region Private Variables
        private bool _resolving;
        #endregion

        #region Behaviour Callbacks
        private void Start() => StartCoroutine(BeginNight());

        private void OnEnable()
        {
            if (m_timeManager)
                m_timeManager.OnActionsDepleted += OnActionsDepleted;
        }

        private void OnDisable()
        {
            if (m_timeManager)
                m_timeManager.OnActionsDepleted -= OnActionsDepleted;
        }
        #endregion

        #region Private Methods
        private NightDefinitionSO GetNight(int number)
        {
            foreach (var night in m_nights)
            {
                if (night && night.NightNumber == number)
                    return night;
            }

            return null;
        }

        private IEnumerator BeginNight()
        {
            var night = GetNight(m_timeManager.CurrentDay);

            if (!night)
            {
                Debug.LogWarning($"NightManager: no night defined for day {m_timeManager.CurrentDay}\n", this);
                yield break;
            }

            GameNotifications.Show(night.OpeningText);
            yield return new WaitForSeconds(m_beatDelay);

            if (night.HasForcedEvent)
            {
                GameNotifications.Show(night.ForcedEventText);
                yield return new WaitForSeconds(m_beatDelay);
            }

            OnNightStarted?.Invoke(night.NightNumber);
        }

        private IEnumerator EndNight()
        {
            _resolving = true;
            OnNightEnded?.Invoke(m_timeManager.CurrentDay);

            var death = m_deathResolver.Resolve();

            if (death)
            {
                GameNotifications.Show(death.OutroText);
                yield return new WaitForSeconds(m_beatDelay);
            }

            // last night is the accusation, no loop after it
            if (m_timeManager.CurrentDay >= m_timeManager.MaxDays)
            {
                Debug.Log("Final night reached, no loop");
                _resolving = false;
                yield break;
            }

            m_timeManager.AdvanceDay();
            _resolving = false;

            yield return BeginNight();
        }
        #endregion

        #region Event Methods
        private void OnActionsDepleted()
        {
            if (_resolving)
                return;

            StartCoroutine(EndNight());
        }
        #endregion
    }
}