using Framework.Core;

namespace Examples
{
    public struct GameApplicationPauseEvent : IEvent
    {
        public bool pause;
        
        public GameApplicationPauseEvent(bool pause)
        {
            this.pause = pause;
        }
    }

    public struct GameApplicationFocusEvent : IEvent
    {
        public bool focus;
        
        public GameApplicationFocusEvent(bool focus)
        {
            this.focus = focus;
        }
    }
}