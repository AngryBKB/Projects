using System.Collections;
using Framework.Logger;
using Framework.Pool;
using UnityEngine;

namespace Framework.Core.Game
{
    public class GameEntry : MonoBehaviour
    {
        protected virtual void Awake()
        {
            Log.Debug("GameEntry Awake");
            GameApplication.quitAction.Add(Release);
        }

        protected virtual IEnumerator Start()
        {
            Log.Debug("GameEntry Start");
            
            var context = GameContext.CreateContext();
            GameContext.SetCurrent(context);

            context.CreateManagers(transform.GetComponentsInChildren<Manager>());
            yield return context.InitManagers();
        }

        private void OnDestroy()
        {
            GameApplication.quitAction.Remove(Release);
            Release();
        }

        protected virtual void Release()
        {
            ClearPool();
            GameContext.ResetCurrent();
        }

        public static void ClearPool()
        {
            ListPool.Clear();
            HashSetPool.Clear();
            DictionaryPool.Clear();
            ReferencePool.Clear();
        }
    }
}