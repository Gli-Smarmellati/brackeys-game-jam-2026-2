using FMODUnity;
using Izinspector.Runtime.PropertyAttributes.Filters;
using UnityEngine;

namespace Runtime.Audio
{
    [AddComponentMenu("Runtime/Audio/Action Sound Player")]
    public class ActionSoundPlayer : MonoBehaviour
    {
        #region Public Methods
        [AnimationEvent]
        public void PlaySound(AnimationEvent evt)
        {
            if (evt.intParameter != 0)
                RuntimeManager.PlayOneShotAttached(evt.stringParameter, gameObject);
            else
                RuntimeManager.PlayOneShot(evt.stringParameter);
        }
        #endregion
    }
}