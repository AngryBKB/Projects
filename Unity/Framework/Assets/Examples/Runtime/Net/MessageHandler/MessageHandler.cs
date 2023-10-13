using Framework.Core;

namespace Examples
{
    public class MessageHandler : IMessageHandler
    {
        public virtual void Run(Session session, IMessage message)
        {
            
        }
    }
    
    public class MessageHandler<T> : IMessageHandler where T : IMessage
    {
        public void Run(Session session, IMessage message)
        {
            Run(session, (T)message);
        }

        protected virtual void Run(Session session, T message)
        {
            
        }
    }
}