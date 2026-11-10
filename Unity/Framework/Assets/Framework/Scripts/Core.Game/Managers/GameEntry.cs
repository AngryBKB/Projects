using System.Collections;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public class GameEntry : MonoBehaviour
    {
        protected virtual void Awake()
        {
            Log.Debug("GameEntry Awake");
            
            var context = GameContext.CreateContext();
            context.CreateManagers(transform.GetComponentsInChildren<Manager>());

            GameContext.SetCurrent(context);
            GameApplication.quitAction.Add(Release);
        }

        protected virtual IEnumerator Start()
        {
            Log.Debug("GameEntry Start");
            yield return GameContext.current.InitManagers();
        }

        private void OnDestroy()
        {
            GameApplication.quitAction.Remove(Release);
            Release();
        }

        private void Release()
        {
            GameContext.ResetCurrent();
        }
    }
}