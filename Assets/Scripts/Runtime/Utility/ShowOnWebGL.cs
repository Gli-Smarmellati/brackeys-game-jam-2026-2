using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.Utility {
    [AddComponentMenu("Utility/Show On WebGL")]
    public class ShowOnWebGL : UIBehaviour
    {
        #region Behaviour Callbacks
        protected override void Awake()
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                Destroy(this);
                return;
            }

            gameObject.SetActive(false);
        }
        #endregion
    }
}