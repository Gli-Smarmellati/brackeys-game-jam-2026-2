using UnityEngine;

namespace Runtime.Interaction.Hints
{
    public class HintTrigger : MonoBehaviour
    {
        [SerializeField] private HintDataSO hintData;

        public void Interact()
        {
            if (hintData == null || HintManager.Instance == null) return;

            string message = hintData.GetValidHint();
            if (!string.IsNullOrEmpty(message))
            {
                HintManager.Instance.ShowHint(message);
            }
        }
    }
}