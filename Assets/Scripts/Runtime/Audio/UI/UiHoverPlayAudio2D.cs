using Runtime.Audio;
using UnityEngine;
using UnityEngine.EventSystems;

[AddComponentMenu("Audio/Hover Play Audio 2D (UI)")]
public class UiHoverPlayAudio2D : UiPlayAudio2D, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData eventData) => PlayAudio();
}