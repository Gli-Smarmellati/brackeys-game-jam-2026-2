using Runtime.Audio;
using UnityEngine;
using UnityEngine.EventSystems;

[AddComponentMenu("Audio/Press Play Audio 2D (UI)")]
public class UiPressPlayAudio2D : UiPlayAudio2D, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData) => PlayAudio();
}