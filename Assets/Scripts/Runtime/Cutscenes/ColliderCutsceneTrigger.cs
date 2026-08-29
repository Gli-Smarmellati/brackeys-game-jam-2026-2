using UnityEngine;
using Runtime.Cutscenes;

public class ColliderCutsceneTrigger : MonoBehaviour
{
    #region Public Variables
    [SerializeField] private string m_cutsceneId;
    #endregion

    #region Behaviour Callbacks
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (!CutsceneManager.Singleton)
        {
            Debug.LogWarning("CutsceneManager is not initialized!\n", this);
            return;
        }

        CutsceneManager.Singleton.PlayCutscene(m_cutsceneId);
        gameObject.SetActive(false);
    }
    #endregion
}