namespace Framework.Core.Game
{
    public struct UICreateEvent
    {
        public UIOperation operation;
        
        public UICreateEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIOpenedEvent
    {
        public UIOperation operation;
        
        public UIOpenedEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIClosingEvent
    {
        public UIOperation operation;
        
        public UIClosingEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIClosedEvent
    {
        public UIOperation operation;
        
        public UIClosedEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIHiddenEvent
    {
        public UIOperation operation;
        
        public UIHiddenEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIShownEvent
    {
        public UIOperation operation;
        
        public UIShownEvent(UIOperation operation)
        {
            this.operation = operation;
        }
    }
    
    public struct UIEscapeEvent
    {
        
    }
}