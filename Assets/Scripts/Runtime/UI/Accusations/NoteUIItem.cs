using Runtime.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class NoteUIItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private Image m_Icon;
        [SerializeField] private TMP_Text m_TitleText;

        public ItemDataSO NoteData { get; private set; }

        private Canvas _rootCanvas;
        private CanvasGroup _canvasGroup;
        private Transform _originalParent;
        private Vector3 _originalPosition;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            _rootCanvas = GetComponentInParent<Canvas>();
        }

        public void Setup(ItemDataSO note)
        {
            NoteData = note;
            Sprite noteIcon = note.GetIcon();
            string noteName = note.GetName();

            if (m_Icon && noteIcon) m_Icon.sprite = noteIcon;
            if (m_TitleText) m_TitleText.text = noteName;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _originalParent = transform.parent;
            _originalPosition = transform.position;
            transform.SetParent(_rootCanvas.transform, true);
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.alpha = 0.75f;
        }

        public void OnDrag(PointerEventData eventData)
        {
            transform.position = eventData.position;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.alpha = 1f;

            transform.SetParent(_originalParent);
            transform.position = _originalPosition;
        }
    }
}