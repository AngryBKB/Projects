using System.Collections;
using UnityEngine;

namespace Framework.Core.Game
{
    public class Manager : MonoBehaviour
    {
        protected internal virtual IEnumerator OnInit()
        {
            yield break;
        }
        
        protected internal virtual IEnumerator OnStart()
        {
            yield break;
        }
        
        //可以访问别的Manager，不要清理数据
        protected internal virtual void OnShutdown()
        {

        }
        
        //清理数据，不要访问别的Manager
        protected internal virtual void OnDispose()
        {
            
        }
        
#if UNITY_EDITOR
        public virtual void ToString(System.Text.StringBuilder builder)
        {
            
        }
#endif
    }
}