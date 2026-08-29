using System.Collections;
using BranchedDialogues.Runtime.Data;
using UnityEngine;
using VariablesSystem.Runtime.Core;

namespace Runtime.Dialogues {
    public class TEST : MonoBehaviour {
        #region Public Variables
        #endregion

        #region Private Variables
        #endregion

        #region Properties
        public Variable<ChoiceList> Choices { get; private set; }
        #endregion

        #region Behaviour Callbacks
        private IEnumerator Start() {
            yield return new WaitForSeconds(1);

            TryGetComponent(out IVariableUser user);
            var choices = new ChoiceList();
            choices.AddRange(new[] { "TEST-A", "TEST-B" });

            Choices = new(user, nameof(Choices), VariableResolution.BlackboardScene, choices);

            yield return new WaitForSeconds(2f);

            choices = Choices.GetValue();
            choices.AddRange(new[] { "TEST-C", "TEST-D" });
        }
        #endregion

        #region Public Methods
        #endregion

        #region Private Methods
        #endregion

        #region Event Methods
        #endregion
    }
}