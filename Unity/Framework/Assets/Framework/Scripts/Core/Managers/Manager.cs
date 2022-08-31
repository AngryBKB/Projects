
using System.Collections;
using UnityEngine;

namespace Framework.Core
{
    public class Manager : MonoBehaviour
    {
        public virtual void Awake()
        {
            
        }

        public virtual IEnumerator Entry()
        {
            yield return null;
        }

        public virtual void Update()
        {
        }

        public virtual void Dispose()
        {
            
        }

        public virtual void OnDestroy()
        {
            Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            return "";
        }
#endif
    }
}