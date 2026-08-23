using Runtime.Audio;
using UnityEngine;
using UnityEngine.EventSystems;

[AddComponentMenu("Audio/Release Play Audio 2D (UI)")]
public class UiReleasePlayAudio2D : UiPlayAudio2D, IPointerDownHandler, IPointerUpHandler
{
    private bool _didClickInside;

    public void OnPointerDown(PointerEventData eventData) => _didClickInside = true;

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_didClickInside)
            PlayAudio();
        _didClickInside = false;
    }
}