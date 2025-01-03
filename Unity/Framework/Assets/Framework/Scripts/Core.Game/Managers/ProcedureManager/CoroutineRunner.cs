using System.Collections;
using UnityEngine;

namespace Framework.Core.Game
{
    public class CoroutineRunner : MonoBehaviour
    {
        public Coroutine Run(IEnumerator enumerator)
        {
            return StartCoroutine(enumerator);
        }
        
        public void Stop()
        {
            StopAllCoroutines();
        }
    }
}