namespace Framework.Core.Game
{
    public struct NetConnectEvent
    {
        
    }
    
    public struct NetDisconnectEvent
    {
        
    }
    
    public struct NetSendEvent
    {
        public IMessage message;
        
        public NetSendEvent(IMessage message)
        {
            this.message = message;
        }
    }
    
    public struct NetCallEvent
    {
        public IRequest request;
        public NetCallEvent(IRequest request)
        {
            this.request = request;
        }
    }
    
    public struct NetResponseEvent
    {
        public IResponse response;
        public NetResponseEvent(IResponse response)
        {
            this.response = response;
        }
    }
}