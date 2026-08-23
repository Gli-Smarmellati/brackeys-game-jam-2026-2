using FMODUnity;
using JetBrains.Annotations;
using UnityEngine;
using Izinspector.Runtime.PropertyAttributes.Filters;

namespace Runtime.Audio
{
    public class AudioAnimationEvent : MonoBehaviour
    {
        [UsedImplicitly, AnimationEvent] // Animation event
        public void PlayFmodEvent(AnimationEvent animationEvent) => RuntimeManager.PlayOneShot(animationEvent.stringParameter, transform.position);
    }
}