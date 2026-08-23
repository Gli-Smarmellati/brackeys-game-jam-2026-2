using System.Collections.Generic;
using Izinspector.Runtime.PropertyAttributes.Filters;
using JetBrains.Annotations;
using SmartUI.Runtime.Data;
using SmartUI.Runtime.UI;
using SmartUI.Runtime.UI.Components;
using UnityEngine;

namespace Runtime.UI
{
    [CreateAssetMenu(menuName = "Data/Tutorial Info", fileName = "New Tutorial Info", order = 0)]
    public class TutorialInfoSO : ScriptableObject
    {
        #region Types
        [System.Serializable]
        private abstract class TutorialElement { }

        [System.Serializable]
        private class TutorialTextElement : TutorialElement {
            [field: SerializeField] public bool IsTitle { get; private set; }
            [field: SerializeField, TextArea(1, 4)] public string Text { get; private set; }
        }

        [System.Serializable]
        private class TutorialImageElement : TutorialElement {
            [field: SerializeField] public Sprite Image { get; private set; }
        }

        [System.Serializable]
        private class TutorialMixedElement : TutorialElement {
            [field: SerializeField] public Sprite Image { get; private set; }
            [field: SerializeField, TextArea(1, 4)] public string Text { get; private set; }
        }
        #endregion

        #region Public Variables
        [SerializeReference] private List<TutorialElement> m_TutorialElements = new();
        #endregion

        #region Private Variables
        #endregion

        #region Behaviour Callbacks
        #endregion

        #region Overrides
        public void PopulateInspector(in InspectorControllerBase inspector) {
            var i = 0;
            foreach (var element in m_TutorialElements) {
                var inspectorInfo = new InspectorControlInfo() {
                    Use = true,
                    Id = $"{++i}"
                };

                switch (element) {
                    case TutorialTextElement textElement:
                        if (!inspector.TryGetNamedControl(textElement.IsTitle ? "TitleBox" : "TextBox", out var field))
                            continue;

                        if (!inspector.TryAppendCustomField(inspectorInfo, (UiLabel)field, out var label))
                            continue;

                        label.SetLabel(textElement.Text);
                        break;
                    case TutorialImageElement imageElement:
                        if (!inspector.TryGetNamedControl("ImageBox", out var imageField))
                            continue;

                        if (!inspector.TryAppendCustomField(inspectorInfo, (UiLabel)imageField, out var image))
                            continue;

                        image.SetIcon(imageElement.Image);
                        break;
                    case TutorialMixedElement mixedElement:
                        if (!inspector.TryGetNamedControl("MixedBox", out var mixedField))
                            continue;

                        if (!inspector.TryAppendCustomField(inspectorInfo, (UiLabel)mixedField, out var mixed))
                            continue;

                        mixed.SetLabel(mixedElement.Text);
                        mixed.SetIcon(mixedElement.Image);
                        break;
                    default:
                        continue;
                }
            }
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        [Button("Add Text"), UsedImplicitly]
        private void AddText() => m_TutorialElements.Add(new TutorialTextElement());
        [Button("Add Image"), UsedImplicitly]
        private void AddImage() => m_TutorialElements.Add(new TutorialImageElement());
        [Button("Add Mixed"), UsedImplicitly]
        private void AddMixed() => m_TutorialElements.Add(new TutorialMixedElement());
        #endregion
    }
}