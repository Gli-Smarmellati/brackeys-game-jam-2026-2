using System.Collections;
using System.Collections.Generic;
using Runtime.Core;
using UnityEngine;

namespace Runtime.Cutscenes
{
    [AddComponentMenu("Cutscenes/Cutscene Manager")]
    public class CutsceneManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameManager m_gameManager;

        [Header("Settings")]
        [SerializeField] private List<CutsceneStep> m_steps = new();
        [SerializeField] private bool m_playOnStart = false;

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
            if (m_gameManager != null)
            {
                m_gameManager.StartCutscene();
            }
            else
            {
                Debug.LogWarning("CutsceneManager: Reference to GameManager is missing.", this);
            }

            foreach (var step in m_steps)
            {
                if (step != null)
                {
                    yield return StartCoroutine(step.Execute());
                }
            }

            if (m_gameManager != null)
            {
                m_gameManager.EndCutscene();
            }
        }
    }
}