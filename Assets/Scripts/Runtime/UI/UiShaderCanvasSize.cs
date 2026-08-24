using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Runtime.UI
{
    [AddComponentMenu("UI/Shader Canvas Size (UI)")]
    [RequireComponent(typeof(Image))]
    [ExecuteAlways]
    public class UiShaderCanvasSize : UIBehaviour
    {
        #region Public Variables
        [SerializeField] private Canvas m_Canvas;
        [SerializeField] private Image m_Image;
        #endregion

        #region Private Variables
        private static readonly int ShaderProp_CanvasSize = Shader.PropertyToID("_CanvasSize");
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
#if UNITY_EDITOR
        protected override void OnValidate()
        {
            m_Canvas = GetComponentInParent<Canvas>();
            m_Image = GetComponent<Image>();
        }
#endif

        private void Update() {
            var size = m_Canvas.renderingDisplaySize;
            m_Image.material.SetVector(ShaderProp_CanvasSize, size);
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}