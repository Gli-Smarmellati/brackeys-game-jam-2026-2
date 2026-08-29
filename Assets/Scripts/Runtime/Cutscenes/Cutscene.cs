using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Runtime.Cutscenes {
    [System.Serializable]
    public class Cutscene : MonoBehaviour, IEnumerable<CutsceneStep> {
        #region Public Variables
        [SerializeField] private List<CutsceneStep> m_steps = new();
        #endregion

        #region Behaviour Callbacks
        private void OnValidate()
        {
            m_steps.Clear();
            m_steps.AddRange(GetComponentsInChildren<CutsceneStep>());
        }
        #endregion

        #region Overrides
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public IEnumerator<CutsceneStep> GetEnumerator() => m_steps.GetEnumerator();
        #endregion

        #region Operators
        public static implicit operator bool(Cutscene cutscene) => !ReferenceEquals(null, cutscene);
        #endregion
    }
}