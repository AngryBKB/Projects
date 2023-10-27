using System.Collections;
using UnityEngine;

namespace Framework.Core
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