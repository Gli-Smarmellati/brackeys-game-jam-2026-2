using System.Collections;
using System.Collections.Generic;
using Runtime.Core;
using UnityEngine;

namespace Runtime.Cutscenes
{
    [AddComponentMenu("Cutscenes/Cutscene Manager")]
    public class CutsceneManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private List<CutsceneStep> m_steps = new();
        [SerializeField] private bool m_playOnStart;

        private void Start()
        {
            if (m_playOnStart)
            {
                PlayCutscene();
            }
        }

        public void PlayCutscene()
        {
            StartCoroutine(CutsceneSequence());
        }

        private IEnumerator CutsceneSequence()
        {
            GameManager.Singleton?.StartCutscene();

            foreach (var step in m_steps)
            {
                if (step)
                    yield return StartCoroutine(step.Execute());
            }

            GameManager.Singleton?.EndCutscene();
        }
    }
}