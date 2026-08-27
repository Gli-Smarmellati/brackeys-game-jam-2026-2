using Runtime.Accusation;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.UI
{
    public class SuspectUICard : MonoBehaviour, IDropHandler
    {
        [Header("UI Elements")]
        [SerializeField] private Image m_Portrait;
        [SerializeField] private TMP_Text m_NameText;
        [SerializeField] private TMP_Text m_EvidenceCountText;
        [SerializeField] private Button m_TogglePoolButton;

        public SuspectSO Suspect { get; private set; }

        private AccusationManager _manager;
        private Transform _possiblePoolContainer;
        private Transform _accusedPoolContainer;

        public void Setup(SuspectSO suspect, AccusationManager manager, Transform possiblePool, Transform accusedPool)
        {
            Suspect = suspect;
            _manager = manager;
            _possiblePoolContainer = possiblePool;
            _accusedPoolContainer = accusedPool;

            if (m_Portrait && suspect.Portrait) m_Portrait.sprite = suspect.Portrait;
            if (m_NameText) m_NameText.text = suspect.SuspectName;

            if (m_TogglePoolButton)
            {
                m_TogglePoolButton.onClick.RemoveAllListeners();
                m_TogglePoolButton.onClick.AddListener(OnTogglePoolClicked);
            }

            UpdateEvidenceUI();
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (eventData.pointerDrag == null) return;

            if (eventData.pointerDrag.TryGetComponent(out NoteUIItem noteItem))
            {
                bool linked = _manager.TryLinkEvidence(Suspect, noteItem.NoteData);
                if (linked)
                {
                    UpdateEvidenceUI();
                }
            }
        }

        private void OnTogglePoolClicked()
        {
            bool isAccused = _manager.IsAccused(Suspect);

            if (isAccused)
            {
                _manager.MoveToPossiblePool(Suspect);
                transform.SetParent(_possiblePoolContainer, false);
            }
            else
            {
                if (_manager.MoveToAccusedPool(Suspect))
                {
                    transform.SetParent(_accusedPoolContainer, false);
                }
            }
        }

        public void UpdateEvidenceUI()
        {
            int count = _manager.GetLinkedEvidenceCount(Suspect);
            int required = _manager ? _manager.MinEvidenceRequired : 3;

            if (m_EvidenceCountText)
                m_EvidenceCountText.text = $"Evidence: {count}/{required}";
        }

        private void OnDestroy()
        {
            if (m_TogglePoolButton)
                m_TogglePoolButton.onClick.RemoveListener(OnTogglePoolClicked);
        }
    }
}