using BranchedDialogues.Runtime.Components;
using BranchedDialogues.Runtime.Core;
using Runtime.Core;
using Runtime.Inventory;
using Runtime.Teleport;
using Runtime.UI;
using UnityEngine;

namespace Runtime.Player
{
    [AddComponentMenu("Player/Player Context")]
    public class PlayerContext : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [field: SerializeField] public InventoryHolder Inventory { get; private set; }
        [field: SerializeField] public NotebookHolder Notebook { get; private set; }
        [field: SerializeField] public Identifiable Identifiable { get; private set; }
        [field: SerializeField] public PlayerMovement Movement { get; private set; }
        [field: SerializeField] public Teleportable Teleport { get; private set; }
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            Inventory ??= GetComponent<InventoryHolder>();
            Notebook ??= GetComponent<NotebookHolder>();
            Identifiable ??= GetComponent<Identifiable>();
            Movement ??= GetComponent<PlayerMovement>();
            Teleport ??= GetComponent<Teleportable>();
        }

        private void Awake()
        {
            GameManager.OnGameStateChanged += OnGameStateChanged;

            DialogueManager.OnDialogueStarting += OnDialogueStarting;
            DialogueManager.OnDialogueEnding += OnDialogueEnding;

            Movement.AllowManualMovement = false; // Enabled on Start
        }

        private void OnDestroy()
        {
            GameManager.OnGameStateChanged -= OnGameStateChanged;

            DialogueManager.OnDialogueStarting -= OnDialogueStarting;
            DialogueManager.OnDialogueEnding -= OnDialogueEnding;
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        private void OnGameStateChanged(GameState state, TutorialInfoSO tutorial) {
            switch (state) {
                case GameState.Playing:
                    Movement.AllowManualMovement = !DialogueManager.TryGetOngoingDialogue(out _);
                    break;
                case GameState.Paused:
                    Movement.AllowManualMovement = false;
                    break;
                case GameState.Journal:
                    Movement.AllowManualMovement = false;
                    break;
                case GameState.Tutorial:
                    Movement.AllowManualMovement = false;
                    break;
                case GameState.GameOver:
                    Movement.AllowManualMovement = false;
                    break;
                default:
                    return;
            }
        }

        private void OnDialogueStarting(DialogueHost host, DialogueSO instance) => Movement.AllowManualMovement = false;

        private void OnDialogueEnding(DialogueHost host, DialogueSO instance) => Movement.AllowManualMovement = GameManager.Singleton.State == GameState.Playing;
        #endregion
    }
}