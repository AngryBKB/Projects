using UnityEngine;

namespace Framework.Core.Game
{
    public class ScreenResolutionChangeChecker : MonoBehaviour
    {
        private int lastWidth;
        private int lastHeight;

        private void Awake()
        {
            var size = SystemHelper.GetScreenSize();
            lastWidth = (int)size.x;
            lastHeight = (int)size.y;
        }

        private void Update()
        {
            var size = SystemHelper.GetScreenSize();
            var width = (int)size.x;
            var height = (int)size.y;
            
            if (width != lastWidth || height != lastHeight)
            {
                var screenResolutionChangedEvent = new ScreenResolutionChangedEvent(new Vector2(lastWidth, lastHeight));
                lastWidth = width;
                lastHeight = height;
                GlobalEvent.Publish(screenResolutionChangedEvent);
            }
        }
    }
}