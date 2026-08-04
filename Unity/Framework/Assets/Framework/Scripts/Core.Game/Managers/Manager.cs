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

        protected virtual void OnDisable()
        {
            Dispose();
        }

        protected virtual void Dispose()
        {
            
        }
        
        private void OnDestroy()
        {
            OnCleanUp();
        }

        protected virtual void OnCleanUp()
        {
            
        }

#if UNITY_EDITOR
        public virtual void ToString(System.Text.StringBuilder builder)
        {
            
        }
#endif
    }
}