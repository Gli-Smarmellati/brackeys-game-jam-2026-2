using System.Collections;
using System.Collections.Generic;
using Runtime.Cutscenes;
using Runtime.Teleport;
using UnityEngine;

public class TeleportationsStep : CutsceneStep
{
    [System.Serializable]
    private sealed class TeleportationData
    {
        [field: SerializeField] public string TeleportId { get; private set; }
        [field: SerializeField] public Teleportable Teleportable { get; private set; }
        [field: SerializeField] public bool UseRotation { get; private set; }
        [field: SerializeField] public bool Instant { get; private set; }

        public void Teleport(System.Action onTeleportationEnded)
        {
            if (Instant)
            {
                Teleportable.Instaport(TeleportId, UseRotation);
                onTeleportationEnded?.Invoke();
            }
            else
                Teleportable.TryTeleportTo(TeleportId, onTeleportationEnded);
        }
    }

    [SerializeField] private List<TeleportationData> m_teleportables = new();

    public override IEnumerator Execute()
    {
        Debug.Log("TeleportationsStep: started\n", this);

        var tpCount = 0;

        void OnTeleportationEnded() => tpCount++;

        foreach (var teleport in m_teleportables)
            teleport.Teleport(OnTeleportationEnded);

        while (tpCount < m_teleportables.Count)
            yield return null;

        Debug.Log("TeleportationsStep: finished\n", this);
    }
}