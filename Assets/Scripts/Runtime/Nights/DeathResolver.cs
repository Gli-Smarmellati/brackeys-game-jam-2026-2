using UnityEngine;

namespace Runtime.Nights
{
    [AddComponentMenu("Nights/Death Resolver")]
    public class DeathResolver : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private ActionManager m_actionManager;

        [Header("Settings")]
        [SerializeField] private DeathDefinitionSO[] m_deaths;
        #endregion

        #region Public Methods
        public DeathDefinitionSO Resolve()
        {
            DeathDefinitionSO best = null;

            foreach (var death in m_deaths)
            {
                if (!death || !death.IsValid(m_actionManager))
                    continue;

                if (!best || death.Priority > best.Priority)
                    best = death;
            }

            if (!best)
                Debug.LogWarning("DeathResolver: no valid death found\nAdd a fallback with no conditions\n", this);

            return best;
        }
        #endregion
    }
}