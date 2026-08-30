using System.Collections;
using Runtime.Audio;
using Runtime.Cutscenes;
using UnityEngine;

public class StartSoundtrackStep : CutsceneStep
{
    [SerializeField, Min(0f)] private float m_delay = 1f;
    [SerializeField] private SoundTrack m_Track = SoundTrack.OST_01;

    public override IEnumerator Execute()
    {
        Invoke(nameof(StartMusic), m_delay);
        yield break;
    }

    private void StartMusic() => MusicManager.Singleton.RequestSoundtrack(m_Track);
}