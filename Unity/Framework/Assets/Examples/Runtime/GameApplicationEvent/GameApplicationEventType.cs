namespace Examples
{
    public struct GameApplicationPauseEvent
    {
        public bool pause;
        
        public GameApplicationPauseEvent(bool pause)
        {
            this.pause = pause;
        }
    }

    public struct GameApplicationFocusEvent
    {
        public bool focus;
        
        public GameApplicationFocusEvent(bool focus)
        {
            this.focus = focus;
        }
    }
}