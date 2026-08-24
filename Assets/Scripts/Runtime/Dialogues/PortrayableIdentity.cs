using BranchedDialogues.Runtime.Core;
using UnityEngine;

namespace Runtime.Dialogues
{
    [CreateAssetMenu(menuName = "Branched Dialogues", fileName = "New Portrayable Identity", order = 0)]
    public class PortrayableIdentity : IdentitySO
    {
        #region Public Variables
        [field: SerializeField] public Sprite Portrait { get; private set; }
        [SerializeField] private IdentityKnowledgeSO m_IdentityKnowledge;
        #endregion

        #region Override
#if UNITY_EDITOR
        public override void SoftReset() => m_IdentityKnowledge?.SoftReset_Editor();
#endif
        #endregion

        #region Public Methods
        public bool TryGetName(out string characterName)
        {
            if (!m_IdentityKnowledge)
            {
                characterName = Name;
                return false;
            }

            characterName = m_IdentityKnowledge.IsKnown ? Name : "Unknown";
            return m_IdentityKnowledge.IsKnown;
        }
        #endregion
    }
}