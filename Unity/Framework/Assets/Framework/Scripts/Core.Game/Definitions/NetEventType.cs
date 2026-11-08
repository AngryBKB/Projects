namespace Framework.Core.Game
{
    public struct NetConnectEvent : IEvent
    {
        
    }
    
    public struct NetDisconnectEvent : IEvent
    {
        
    }
    
    public struct NetSendEvent : IEvent
    {
        public IMessage message;
        
        public NetSendEvent(IMessage message)
        {
            this.message = message;
        }
    }
    
    public struct NetCallEvent : IEvent
    {
        public IRequest request;
        public NetCallEvent(IRequest request)
        {
            this.request = request;
        }
    }
    
    public struct NetResponseEvent : IEvent
    {
        public IResponse response;
        public NetResponseEvent(IResponse response)
        {
            this.response = response;
        }
    }
}