using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class GameApplicationEventChecker : MonoBehaviour
    {
        private void OnApplicationPause(bool pause)
        {
            GameApplication.eventBus.Publish(new GameApplicationPauseEvent(pause));
        }

        private void OnApplicationFocus(bool focus)
        {
            GameApplication.eventBus.Publish(new GameApplicationFocusEvent(focus));
        }
    }
}