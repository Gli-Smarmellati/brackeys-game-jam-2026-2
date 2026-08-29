using Izinspector.Runtime.Types;
using Runtime.Nights;
using UnityEngine;

namespace Runtime.Core
{
    [AddComponentMenu("Core/Master Manager")]
    public class MasterManager : SingletonBehaviour<MasterManager>
    {
        #region Public Variables
        [field: SerializeField] public TimeManager Time { get; private set; }
        [field: SerializeField] public ActionManager Actions { get; private set; }
        [field: SerializeField] public DeathResolver Deaths { get; private set; }
        [field: SerializeField] public NightManager Nights { get; private set; }
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            Time = GetComponentInChildren<TimeManager>();
            Actions = GetComponentInChildren<ActionManager>();
            Deaths = GetComponentInChildren<DeathResolver>();
            Nights = GetComponentInChildren<NightManager>();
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