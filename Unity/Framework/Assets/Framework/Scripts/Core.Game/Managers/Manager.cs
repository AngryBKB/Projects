using System.Collections;
using UnityEngine;

namespace Framework.Core.Game
{
    public class Manager : MonoBehaviour
    {
        public virtual IEnumerator Init()
        {
            yield break;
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