using Runtime.Cutscenes;
using UnityEngine;

namespace Runtime.Nights
{
    public delegate void NightEventHandler(DeathDefinitionSO deathCause, NightDefinitionSO nextNight, bool isLastNight, System.Action animationEndedCallback);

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
        [SerializeField] private string m_respawnCutsceneId = "RESPAWN";

        public event NightEventHandler OnChangeNight;
        #endregion

        #region Behaviour Callbacks
        // private void Start() => SolveNightChange();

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

        private void SolveNightChange()
        {
            var isLastNight = m_timeManager.CurrentDay >= m_timeManager.MaxDays;

            var death = m_deathResolver.Resolve();
            var nextNight = GetNight(m_timeManager.CurrentDay + 1);

            OnChangeNight?.Invoke(death, nextNight, isLastNight, OnNightTransitionEnded);
        }
        #endregion

        #region Event Methods
        private void OnActionsDepleted()
        {
            Debug.Log("Actions Depleted: solving night\n", this);
            SolveNightChange();
        }

        private void OnNightTransitionEnded()
        {
            string introId = $"INTRO-{m_timeManager.CurrentDay}";

            if (m_timeManager.CurrentDay <= 1)
            {
                CutsceneManager.Singleton.PlayCutscene(introId);
                return;
            }

            CutsceneManager.Singleton.PlayCutscene(m_respawnCutsceneId, () => CutsceneManager.Singleton.PlayCutscene(introId));
        }
        #endregion
    }
}