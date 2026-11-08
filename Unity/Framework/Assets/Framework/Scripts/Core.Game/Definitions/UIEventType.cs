namespace Framework.Core.Game
{
    public struct UICreateEvent : IEvent
    {
        public UIOperation operation;
        
        public UICreateEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIOpenedEvent : IEvent
    {
        public UIOperation operation;
        
        public UIOpenedEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIClosingEvent : IEvent
    {
        public UIOperation operation;
        
        public UIClosingEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIClosedEvent : IEvent
    {
        public UIOperation operation;
        
        public UIClosedEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIHiddenEvent : IEvent
    {
        public UIOperation operation;
        
        public UIHiddenEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIShownEvent : IEvent
    {
        public UIOperation operation;
        
        public UIShownEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIEscapeEvent : IEvent
    {
        
    }
}