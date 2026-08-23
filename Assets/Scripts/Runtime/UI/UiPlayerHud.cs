// using Runtime.Core;
using SmartUI.Runtime.Core;
using UnityEngine;

namespace Runtime.UI
{
    [AddComponentMenu("UI/Player HUD (UI)")]
    public class UiPlayerHud : UISingleton<UiPlayerHud>
    {
        #region Public Variables
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        protected override void Start()
        {
            // TODO - Relink GameManager for player's context
            // var player = GameManager.Singleton.GetPlayer();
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