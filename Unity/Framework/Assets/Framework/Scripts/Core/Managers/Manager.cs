
using System.Collections;
using UnityEngine;

namespace Framework.Core
{
    public class Manager : MonoBehaviour
    {
        protected virtual void Awake()
        {
            
        }

        public virtual IEnumerator Init()
        {
            yield break;
        }

        protected virtual void Update()
        {
            
        }

        public virtual void Dispose()
        {
            
        }

        protected virtual void OnDestroy()
        {
            Dispose();
        }

#if UNITY_EDITOR
        public virtual void ToString(System.Text.StringBuilder builder)
        {
            
        }
#endif
    }
}