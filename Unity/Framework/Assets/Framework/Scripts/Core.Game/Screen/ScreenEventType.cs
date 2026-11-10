using UnityEngine;

namespace Framework.Core.Game
{
    public struct ScreenResolutionChangedEvent : IEvent
    {
        public Vector2 lastResolution;
        
        public ScreenResolutionChangedEvent(Vector2 lastResolution)
        {
            this.lastResolution = lastResolution;
        }
    }
}