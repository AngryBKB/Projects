using System.Collections;
using UnityEngine;

namespace Framework.Core.Game
{
    public class Manager : MonoBehaviour
    {
        private bool shutdown;
        private bool disposed;

        public virtual IEnumerator Init()
        {
            yield break;
        }

        internal void Shutdown()
        {
            if (shutdown)
            {
                return;
            }

            shutdown = true;
            OnShutdown();
        }
        
        protected virtual void OnShutdown()
        {
            
        }
        
        internal void Dispose()
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            OnDispose();
        }

        protected virtual void OnDispose()
        {
            
        }

        protected virtual void OnDestroy()
        {
            Shutdown();
            Dispose();
        }

#if UNITY_EDITOR
        public virtual void ToString(System.Text.StringBuilder builder)
        {
            
        }
#endif
    }
}