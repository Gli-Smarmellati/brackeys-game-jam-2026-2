using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SmartUI.Runtime.UI.Feedbacks {
    [AddComponentMenu("UI/Feedbacks/Graphic Color Delegator (UI)")]
    public class UiGraphicColorDelegator : Graphic {
        #region Public Variables
        [SerializeField] private List<Graphic> m_targets = new();
        #endregion

        #region Behaviour Callbacks


        public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha) {
            base.CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha);
            m_targets.ForEach(target => target.CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha));
        }

        public override void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha, bool useRGB) {
            base.CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha, useRGB);
            m_targets.ForEach(target => target.CrossFadeColor(targetColor, duration, ignoreTimeScale, useAlpha, useRGB));
        }
        #endregion
    }
}