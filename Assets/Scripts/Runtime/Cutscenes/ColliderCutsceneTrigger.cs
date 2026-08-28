using UnityEngine;
using Runtime.Cutscenes;

public class ColliderCutsceneTrigger : MonoBehaviour
{
    [SerializeField] private CutsceneManager m_cutsceneManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            m_cutsceneManager.PlayCutscene();
            gameObject.SetActive(false); 
        }
    }
}