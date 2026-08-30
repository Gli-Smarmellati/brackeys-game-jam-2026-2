using UnityEngine;

namespace Runtime.Interaction.Hints
{
    public class HintTrigger : MonoBehaviour
    {
        [SerializeField] private HintDataSO hintData;

        public void ToggleHint(bool show)
        {
            if (show)
                ShowHint();
            else
                HideHint();
        }

        public void ShowHint()
        {
            if (hintData == null || HintManager.Instance == null) return;

            string message = hintData.GetValidHint();
            if (!string.IsNullOrEmpty(message))
            {
                HintManager.Instance.ShowHint(message);
            }
        }

        public void HideHint()
        {
            if (hintData == null || HintManager.Instance == null) return;

            HintManager.Instance.HideHint();
        }
    }
}