namespace Examples
{
    public struct ExampleRoomPlayerEnterEvent
    {
        
    }
    
    public struct ExampleRoomPlayerLeaveEvent
    {
        
    }
    
    public struct ExampleSetHomeownerEvent
    {
        
    }
    
    public struct ExampleHideMainUIEvent
    {
        
    }
    
    public struct ExampleShowMainUIEvent
    {
        public bool playOpenAnim;
        
        public ExampleShowMainUIEvent(bool playOpenAnim)
        {
            this.playOpenAnim = playOpenAnim;
        }
    }
    
    public struct ExampleReceiveChatEvent
    {
        
    }
    
    public struct ExampleChatPulledEvent
    {
        public int insertCount;
        
        public ExampleChatPulledEvent(int insertCount)
        {
            this.insertCount = insertCount;
        }
    }
}