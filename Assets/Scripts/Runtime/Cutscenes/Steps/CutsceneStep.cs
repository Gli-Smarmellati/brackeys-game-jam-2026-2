using System.Collections;
using UnityEngine;

namespace Runtime.Cutscenes
{
    public abstract class CutsceneStep : MonoBehaviour
    {
        public abstract IEnumerator Execute();
    }
}