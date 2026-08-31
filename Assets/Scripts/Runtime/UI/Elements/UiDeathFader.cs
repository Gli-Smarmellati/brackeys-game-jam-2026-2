using System.Collections;
using Runtime.Audio;
using Runtime.Core;
using Runtime.Nights;
using SmartUI.Runtime.UI.Components;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.UI.Elements
{
    [AddComponentMenu("UI/Effects/Death Fader (UI)")]
    public class UiDeathFader : UIBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private CanvasGroup m_FaderGroup;
        [SerializeField] private CanvasGroup m_NarrationGroup;
        [SerializeField] private TMP_Text m_NarrationText;

        [Space]
        [SerializeField] private UiButton m_continueButton;
        [SerializeField] private GameObject m_continuePrompt;

        [Header("Settings")]
        [SerializeField] private float m_FadeTime = .5f;
        #endregion

        #region Private Variables
        private TextFx.TextFxController _textFxController;

        private bool _continue;

        private Coroutine _cutsceneCoroutine;
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        protected override void OnValidate() => m_FaderGroup ??= GetComponent<CanvasGroup>();
#endif

        protected override void Awake()
        {
            m_NarrationText.TryGetComponent(out _textFxController);
            m_continueButton.OnClicked += _ => {
                Debug.Log("Continueing...\n", this);
                _continue = true;
            };
            m_FaderGroup.alpha = 0f;
            m_FaderGroup.blocksRaycasts = false;
        }

        protected override void Start()
        {
            if (!Application.isPlaying)
                return;

            if (!MasterManager.Singleton)
                return;

            MasterManager.Singleton.Nights.OnChangeNight += OnChangeNight;
        }

        protected override void OnDestroy()
        {
            if (!Application.isPlaying)
                return;

            if (!MasterManager.Singleton)
                return;

            MasterManager.Singleton.Nights.OnChangeNight -= OnChangeNight;
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        private IEnumerator CutsceneCO(DeathDefinitionSO deathCause, NightDefinitionSO nextNight, bool isLastNight, System.Action transitionEndedCallback)
        {
            GameManager.Singleton.StartCutscene();

            m_NarrationText.text = deathCause.OutroText;
            m_NarrationGroup.alpha = 1;
            // _textFxController.

            DynamicMusicSceneController.Singleton.StopCurrentMusic(MasterManager.Singleton.Time.CurrentDay + 1);
            m_FaderGroup.blocksRaycasts = true;
            yield return FadeCO(m_FaderGroup, 1f);

            // CONTINUE...
            _continue = false;
            m_continuePrompt.SetActive(true);
            yield return new WaitUntil(() => _continue);
            m_continuePrompt.SetActive(false);

            if (isLastNight)
            {
                GameManager.Singleton?.LoseGame("You were unable to resolve your killing before the fifth night, there are no more attempts left for you...");
                transitionEndedCallback?.Invoke();
                yield break;
            }

            MasterManager.Singleton.Time.AdvanceDay();

            // CHANGE TEXT...
            yield return FadeCO(m_NarrationGroup, 0f);
            m_NarrationText.text = nextNight.OpeningText;
            yield return FadeCO(m_NarrationGroup, 1f);

            // CONTINUE...
            _continue = false;
            m_continuePrompt.SetActive(true);
            yield return new WaitUntil(() => _continue);
            m_continuePrompt.SetActive(false);

            if (nextNight.HasForcedEvent) {
                // CHANGE TEXT...
                yield return FadeCO(m_NarrationGroup, 0f);
                m_NarrationText.text = nextNight.ForcedEventText;
                yield return FadeCO(m_NarrationGroup, 1f);
            }

            // CONTINUE...
            _continue = false;
            m_continuePrompt.SetActive(true);
            yield return new WaitUntil(() => _continue);
            m_continuePrompt.SetActive(false);

            deathCause.GiveNoteToPlayer();

            DynamicMusicSceneController.Singleton.PlayProperMusic(MasterManager.Singleton.Time.CurrentDay);
            GameManager.Singleton?.EndCutscene();
            transitionEndedCallback?.Invoke();

            yield return FadeCO(m_FaderGroup, 0f);
            m_FaderGroup.blocksRaycasts = false;
        }

        private IEnumerator FadeCO(CanvasGroup target, float alpha)
        {
            var startAlpha = target.alpha;

            var t = 0f;
            while (t < m_FadeTime)
            {
                t += Time.deltaTime;
                target.alpha = Mathf.Lerp(startAlpha, alpha, t / m_FadeTime);
                yield return null;
            }

            target.alpha = alpha;
        }
        #endregion

        #region Event Methods
        private void OnChangeNight(DeathDefinitionSO deathCause, NightDefinitionSO nextNight, bool isLastNight, System.Action transitionEndedCallback)
        {
            if (_cutsceneCoroutine != null)
                StopCoroutine(_cutsceneCoroutine);

            _cutsceneCoroutine = StartCoroutine(CutsceneCO(deathCause, nextNight, isLastNight, transitionEndedCallback));
        }
        #endregion
    }
}