using Izinspector.Runtime.Types;
using Runtime.Player;
using Runtime.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Runtime.Core
{
    public delegate void GameStateChangeEventHandler(GameState state, TutorialInfoSO tutorial = null);
    public delegate void GameEndEventHandler(string endingReason);

    public enum GameState {
        Playing,
        Paused,
        Journal,
        Tutorial,
        GameOver,
        Cutscene
    }

    [AddComponentMenu("Core/Game Manager")]
    public class GameManager : SingletonBehaviour<GameManager>
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private PlayerContext m_Player;

        [Header("Settings")]
        [SerializeField, TextArea(2, 4)] private string m_playerDeathLoseReason;

        [Header("Inputs")]
        [SerializeField] private InputActionAsset m_Inputs;
        #endregion

        #region Private Variables
        private InputAction _pauseAction;
        private InputAction _openJournalAction;

        private int _cutsceneDepth;
        #endregion

        #region Properties
        public GameState State { get; private set; }

        public static GameStateChangeEventHandler OnGameStateChanged;
        public static GameEndEventHandler OnGameEnd;
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
#if UNITY_EDITOR
            if (!transform.root.parent)
                return;
#endif

            if (!m_Player)
                m_Player = FindAnyObjectByType<PlayerContext>();
        }

        protected override void OnAwaken()
        {
            _pauseAction = m_Inputs.FindAction("Pause");
            _pauseAction.performed += OnPauseInput;
            _pauseAction.Enable();

            _openJournalAction = m_Inputs.FindAction("Journal");
            _openJournalAction.performed += OnOpenJournalInput;
            _openJournalAction.Enable();

            State = GameState.Playing;
        }

        private void Start()
        {
            if (LogInfo()) Debug.Log($"GameManager started as {State}\n");
            OnGameStateChanged?.Invoke(State);
        }

        protected override void OnBeforeDestroy()
        {
            ResumeGame();

            _pauseAction.performed -= OnPauseInput;
            _pauseAction.Disable();

            _openJournalAction.performed -= OnOpenJournalInput;
            _openJournalAction.Disable();
        }
        #endregion

        #region Public Methods
        public PlayerContext GetPlayer() => m_Player;

        public void PauseGame()
        {
            if (State != GameState.Playing)
            {
                if (LogWarning()) Debug.LogWarning("Couldn't pause the game\nGame is not running\n", this);
                return;
            }

            State = GameState.Paused;
            if (LogInfo()) Debug.Log($"GameManager changed to {State}\n");
            OnGameStateChanged?.Invoke(State);
            Time.timeScale = 0;
        }

        public void ResumeGame()
        {
            if (State != GameState.Paused)
            {
                if (LogWarning()) Debug.LogWarning("Couldn't resume the game\nGame is not paused\n", this);
                return;
            }

            State = GameState.Playing;
            if (LogInfo()) Debug.Log($"GameManager changed to {State}\n");
            OnGameStateChanged?.Invoke(State);
            Time.timeScale = 1;
        }

        public void OpenJournal()
        {
            if (State != GameState.Playing)
            {
                if (LogWarning()) Debug.LogWarning("Couldn't open journal\nGame is not running\n", this);
                return;
            }

            State = GameState.Journal;
            if (LogInfo()) Debug.Log($"GameManager changed to {State}\n");
            OnGameStateChanged?.Invoke(State);
        }

        public void CloseJournal()
        {
            if (State != GameState.Journal)
            {
                if (LogWarning()) Debug.LogWarning("Couldn't close journal\nGame is not in journal mode\n", this);
                return;
            }

            State = GameState.Playing;
            if (LogInfo()) Debug.Log($"GameManager changed to {State}\n");
            OnGameStateChanged?.Invoke(State);
        }

        public void RequestTutorial(TutorialInfoSO tutorial)
        {
            if (State != GameState.Playing && State != GameState.Tutorial)
            {
                if (LogWarning()) Debug.LogWarning("Couldn't request tutorial\nGame is not running and it's not in a tutorial either\n", this);
                return;
            }

            State = GameState.Tutorial;
            if (LogInfo()) Debug.Log($"GameManager changed to {State}\n");
            OnGameStateChanged?.Invoke(State, tutorial);
            Time.timeScale = 0;
        }

        public void LoseGame(string reason)
        {
            if (State == GameState.GameOver)
            {
                if (LogWarning()) Debug.LogWarning("Game is already over\n", this);
                return;
            }

            State = GameState.GameOver;
            OnGameEnd?.Invoke($"{reason}\n\nDo you wish to try again?");
            if (LogInfo()) Debug.Log($"GameManager changed to {State}\n");
            OnGameStateChanged?.Invoke(State);
            Time.timeScale = 0;
        }

        public void WinGame(string reason)
        {
            if (State == GameState.GameOver)
            {
                if (LogWarning()) Debug.LogWarning("Game is already over\n", this);
                return;
            }

            State = GameState.GameOver;
            OnGameEnd?.Invoke($"{reason}\n\nThanks for playing!");
            if (LogInfo()) Debug.Log($"GameManager changed to {State}\n");
            OnGameStateChanged?.Invoke(State);
            Time.timeScale = 0;
        }

        public void StartCutscene()
        {
            if (State != GameState.Playing && State != GameState.Cutscene)
            {
                if (LogWarning()) Debug.LogWarning("Couldn't start cutscene\nGame is not running nor it's in a cutscene\n", this);
                return;
            }

            _cutsceneDepth++;

            if (State == GameState.Cutscene)
                return;

            State = GameState.Cutscene;
            if (LogInfo()) Debug.Log($"GameManager changed to {State}\n");
            OnGameStateChanged?.Invoke(State);
        }

        public void EndCutscene()
        {
            if (State != GameState.Cutscene)
            {
                if (LogWarning()) Debug.LogWarning("Couldn't end cutscene\nGame is not in a cutscene\n", this);
                return;
            }

            _cutsceneDepth = Mathf.Max(0, _cutsceneDepth - 1);

            if (_cutsceneDepth > 0)
                return;

            State = GameState.Playing;
            if (LogInfo()) Debug.Log($"GameManager changed to {State}\n");
            OnGameStateChanged?.Invoke(State);
        }
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnPauseInput(InputAction.CallbackContext context)
        {
            if (State == GameState.Playing)
                PauseGame();
            else if (State == GameState.Paused)
                ResumeGame();
        }

        private void OnOpenJournalInput(InputAction.CallbackContext ctx)
        {
            if (State == GameState.Playing)
                OpenJournal();
            else if (State == GameState.Journal)
                CloseJournal();
        }
        #endregion
    }
}