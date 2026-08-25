using System.Collections.Generic;
using Runtime.Core;
using SmartUI.Runtime.UI.Components;
using UnityEngine;

namespace Runtime.UI.Pages
{
    [AddComponentMenu("UI/Inventory/Notebook Page (UI)")]
    public class UiNotebookPage : UiPage
    {
        #region Public Variables
        [Header("Prefabs")]
        [SerializeField] private UiLabel m_ParagraphPrefab;

        [Header("References")]
        [SerializeField] private RectTransform m_ParagraphsContainer;

        [Header("Settings")]
        [SerializeField] private Color m_HighlightColor = new(0.23f, 0.47f, 0.73f);
        #endregion

        #region Private Variables
        private string _colorFormatIn;

        private readonly List<UiLabel> _paragraphs = new();
        #endregion

        #region Behaviour Callbacks
        protected override void Awake()
        {
            base.Awake();

            PrepareColorFormat();
            GetExistingParagraphs();
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            if (!GameManager.Singleton)
                return;

            PopulateNotebook();
        }
        #endregion

        #region Private Methods
        private void PrepareColorFormat() => _colorFormatIn = $"<color=#{ColorUtility.ToHtmlStringRGB(m_HighlightColor)}>";

        private void GetExistingParagraphs() => _paragraphs.AddRange(m_ParagraphsContainer.GetComponentsInChildren<UiLabel>());

        private void EnsureParagraphsAmount(int count)
        {
            var delta = _paragraphs.Count - count;
            switch (delta)
            {
                case > 0:
                    for (var i = _paragraphs.Count - 1; i >= count; i--)
                        _paragraphs[i].gameObject.SetActive(false);
                    break;
                case < 0:
                    for (var i = _paragraphs.Count; i < count; i++)
                    {
                        var card = Instantiate(m_ParagraphPrefab, m_ParagraphsContainer);
                        _paragraphs.Add(card);
                    }
                    break;
            }
        }

        private void PopulateNotebook()
        {
            var player = GameManager.Singleton.GetPlayer();
            var notebook = player.Notebook;
            var notes = notebook.GetNotes();
            EnsureParagraphsAmount(notes.Count);

            for (var i = 0; i < notes.Count; i++)
            {
                var item = notes[i];
                var paragraph = _paragraphs[i];
                var description = item.GetDescription()
                    .Replace("[", _colorFormatIn)
                    .Replace("]", "</color>");
                paragraph.SetLabel(description);
                paragraph.gameObject.SetActive(true);
            }
        }
        #endregion
    }
}