using Runtime.Cutscenes;
using System.Collections;
using UnityEngine;

public class WaitStep : CutsceneStep
{
    [SerializeField] private float m_duration = 2f;
    public override IEnumerator Execute()
    {
        yield return new WaitForSeconds(m_duration);
    }
}
