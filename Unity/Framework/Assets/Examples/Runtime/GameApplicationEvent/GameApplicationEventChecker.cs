using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class GameApplicationEventChecker : MonoBehaviour
    {
        private void OnApplicationPause(bool pause)
        {
            GameApplication.events.Dispatch(GameApplicationEventType.OnApplicationPause, pause);
        }

        private void OnApplicationFocus(bool focus)
        {
            GameApplication.events.Dispatch(GameApplicationEventType.OnApplicationFocus, focus);
        }
    }
}