using Runtime.Audio;
using UnityEngine;
using UnityEngine.EventSystems;

[AddComponentMenu("Audio/Click Play Audio 2D (UI)")]
public class UiClickPlayAudio2D : UiPlayAudio2D, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData) => PlayAudio();
}