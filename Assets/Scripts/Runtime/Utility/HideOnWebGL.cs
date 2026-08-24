using UnityEngine;
using UnityEngine.EventSystems;

namespace Runtime.Utility
{
    [AddComponentMenu("Utility/Hide On WebGL")]
    public class HideOnWebGL : UIBehaviour
    {
        #region Behaviour Callbacks
        protected override void Awake()
        {
            if (Application.platform != RuntimePlatform.WebGLPlayer)
            {
                Destroy(this);
                return;
            }

            gameObject.SetActive(false);
        }
        #endregion
    }
}