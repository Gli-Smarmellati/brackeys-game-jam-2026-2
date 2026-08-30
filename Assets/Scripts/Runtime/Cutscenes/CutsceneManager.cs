using System.Collections;
using System.Collections.Generic;
using Izinspector.Runtime.Types;
using Runtime.Core;
using UnityEngine;

namespace Runtime.Cutscenes
{
    [AddComponentMenu("Cutscenes/Cutscene Manager")]
    public class CutsceneManager : SingletonBehaviour<CutsceneManager>
    {
        #region Public Variables
        [Header("Settings")]
        [SerializeField] private List<Cutscene> m_cutscenes = new();
        [SerializeField] private string m_playOnStart;
#if UNITY_EDITOR
        public bool skipCutscenes;
#endif
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_cutscenes.Clear();
            m_cutscenes.AddRange(GetComponentsInChildren<Cutscene>());
        }

        protected override void OnAwaken()
        {
            foreach (var cutscene in m_cutscenes)
                cutscene.gameObject.SetActive(false);
        }

        private void Start()
        {
            if (string.IsNullOrWhiteSpace(m_playOnStart))
                return;

            PlayCutscene(m_playOnStart);
        }
        #endregion

        #region Public Methods
        public void PlayCutscene(string id) => PlayCutscene(id, null);

        public void PlayCutscene(string id, System.Action cutsceneEndCallback)
        {
#if UNITY_EDITOR
            if (skipCutscenes)
            {
                Debug.Log("Skipping cutscene\n", this);
                return;
            }
#endif

            var cutscene = m_cutscenes.Find(c => c.name == id);
            if (!cutscene)
            {
                Debug.LogError($"Cutscene with id {id} not found\n", this);
                return;
            }

            StartCoroutine(CutsceneSequence(cutscene, cutsceneEndCallback));
        }
        #endregion

        #region Private Methods
        private IEnumerator CutsceneSequence(Cutscene cutscene, System.Action cutsceneEndCallback = null)
        {
            while (!GameManager.Singleton)
            {
                Debug.Log("CutsceneManger is waiting for GameManager to initialize...\n", this);
                yield return null;
            }

            Debug.Log("Starting cutscene...\n", this);
            GameManager.Singleton?.StartCutscene();

            cutscene.gameObject.SetActive(true);

            foreach (var step in cutscene)
            {
                if (step)
                    yield return StartCoroutine(step.Execute());
            }

            cutscene.gameObject.SetActive(false);

            GameManager.Singleton?.EndCutscene();
            cutsceneEndCallback?.Invoke();
            Debug.Log("...cutscene ending\n", this);
        }
        #endregion
    }
}