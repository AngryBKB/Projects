using Framework.Core;

namespace Examples
{
    public struct ExampleRoomPlayerEnterEvent : IEvent
    {
        
    }
    
    public struct ExampleRoomPlayerLeaveEvent : IEvent
    {
        
    }
    
    public struct ExampleSetHomeownerEvent : IEvent
    {
        
    }
    
    public struct ExampleHideMainUIEvent : IEvent
    {
        
    }
    
    public struct ExampleShowMainUIEvent : IEvent
    {
        public bool playOpenAnim;
        
        public ExampleShowMainUIEvent(bool playOpenAnim)
        {
            this.playOpenAnim = playOpenAnim;
        }
    }
    
    public struct ExampleReceiveChatEvent : IEvent
    {
        
    }
    
    public struct ExampleChatPulledEvent : IEvent
    {
        public int insertCount;
        
        public ExampleChatPulledEvent(int insertCount)
        {
            this.insertCount = insertCount;
        }
    }

    public struct LowMemoryEvent : IEvent
    {
        
    }
}