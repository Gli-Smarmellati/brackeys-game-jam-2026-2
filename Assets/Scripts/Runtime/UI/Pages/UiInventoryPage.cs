using System.Collections.Generic;
using System.Linq;
using Runtime.Core;
using Runtime.Inventory;
using Runtime.UI.Notifications;
using SmartUI.Runtime.UI.Components;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.UI.Pages
{
    [AddComponentMenu("UI/Inventory/Inventory Page (UI)")]
    public class UiInventoryPage : UiPage
    {
        #region Public Variables
        [Header("Prefabs")]
        [SerializeField] private UiCard m_CardPrefab;

        [Header("References")]
        [SerializeField] private RectTransform m_CardsContainer;

        [Space]
        [SerializeField] private Image m_ItemPreviewImage;
        [SerializeField] private TMP_Text m_ItemNameText;
        [SerializeField] private TMP_Text m_ItemDescriptionText;

        [Header("Settings")]
        [SerializeField] private ItemType m_Filter = ~ItemType.Note;

        [Space]
        [SerializeField] private Color m_HighlightColor = new(0.23f, 0.47f, 0.73f);
        #endregion

        #region Private Variables
        private string _colorFormatIn;

        private readonly List<UiCard> _cards = new();
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();

            GetExistingCards();
            PrepareColorFormat();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            if (!GameManager.Singleton)
                return;

            PopulateInventory();

            if (_cards.Count <= 0 || _cards.Count(c => c && c.gameObject.activeSelf) <= 0)
            {
                OnNoCards();
                return;
            }

            try
            {
                EventSystem.current?.SetSelectedGameObject(_cards[0].gameObject);
            }
            catch
            {
                _cards[0].Select();
            }

            OnCardSelected(_cards[0]);
        }
        #endregion

        #region Private Methods
        private void PrepareColorFormat() => _colorFormatIn = $"<color=#{ColorUtility.ToHtmlStringRGB(m_HighlightColor)}>";

        private void GetExistingCards()
        {
            _cards.AddRange(m_CardsContainer.GetComponentsInChildren<UiCard>());
            foreach (var card in _cards)
            {
                card.onSelected.AddListener(OnCardSelected);
                card.gameObject.SetActive(false);
            }
        }

        private void EnsureCardsAmount(int count)
        {
            var delta = _cards.Count - count;
            switch (delta)
            {
                case > 0:
                    for (var i = _cards.Count - 1; i >= count; i--)
                        _cards[i].gameObject.SetActive(false);
                    break;
                case < 0:
                    for (var i = _cards.Count; i < count; i++)
                    {
                        var card = Instantiate(m_CardPrefab, m_CardsContainer);
                        card.onSelected.AddListener(OnCardSelected);
                        card.gameObject.SetActive(false);
                        _cards.Add(card);
                    }
                    break;
            }
        }

        private void PopulateInventory()
        {
            var player = GameManager.Singleton.GetPlayer();
            var inventory = player.Inventory;
            var items = inventory.GetItemsOfType(m_Filter);
            EnsureCardsAmount(items.Count);

            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                var card = _cards[i];
                item.GetAll(out var itemIcon, out var itemName, out var itemDescription);
                card.SetImage(itemIcon);
                card.SetInfo(itemName, itemDescription);
                card.Data = item;
                card.gameObject.SetActive(true);
            }
        }
        #endregion

        #region Event Methods
        private void OnNoCards()
        {
            m_ItemPreviewImage.sprite = null;
            m_ItemPreviewImage.enabled = false;

            m_ItemNameText.text = string.Empty;
            m_ItemDescriptionText.text = string.Empty;
        }

        private void OnCardSelected(UiCard card)
        {
            if (card.Data is not ItemDataSO itemData)
                return;

            m_ItemPreviewImage.sprite = itemData.GetIcon();
            m_ItemPreviewImage.enabled = m_ItemPreviewImage.sprite;

            m_ItemNameText.text = itemData.GetName();

            var description = itemData.GetDescription()
                .Replace("[", _colorFormatIn)
                .Replace("]", "</color>");
            m_ItemDescriptionText.text = description;
        }
        #endregion
    }
}