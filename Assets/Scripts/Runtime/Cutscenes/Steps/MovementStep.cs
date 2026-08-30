using System.Collections;
using Runtime.Cutscenes;
using Runtime.Player;
using UnityEngine;

public class MovementStep : CutsceneStep
{
    [System.Serializable]
    private sealed class WalkToData
    {
        [field: SerializeField] public string TeleportId { get; private set; }
        [field: SerializeField] public PlayerMovement Movement { get; private set; }

        public void Move(System.Action onTeleportationEnded) => Movement.TryMoveTo(TeleportId, onTeleportationEnded);
    }

    [SerializeField] private WalkToData m_movement;

    public override IEnumerator Execute()
    {
        Debug.Log("MovementStep: started\n", this);

        bool done = false;
        void OnTeleportationEnded() => done = true;

        m_movement.Move(OnTeleportationEnded);

        while (!done)
            yield return null;

        Debug.Log("MovementStep: finished\n", this);
    }
}