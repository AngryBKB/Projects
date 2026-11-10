using Framework.Core;
using Framework.Core.Game;
using UnityEngine;

namespace Examples
{
    public class GameApplicationEventChecker : MonoBehaviour
    {
        private void OnApplicationPause(bool pause)
        {
            GlobalEvent.Publish(new GameApplicationPauseEvent(pause));
        }

        private void OnApplicationFocus(bool focus)
        {
            GlobalEvent.Publish(new GameApplicationFocusEvent(focus));
        }
    }
}