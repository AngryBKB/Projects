using System;

namespace Framework.Core
{
    public struct Subscription<T> : IDisposable where T : struct
    {
        private readonly EventBus eventBus;
        private EventHandler<T> handler;
        
        public Subscription(EventBus eventBus, EventHandler<T> handler)
        {
            this.eventBus = eventBus;
            this.handler = handler;
        }
        
        public void Dispose()
        {
            if (eventBus != null && handler != null)
            {
                eventBus.Unsubscribe(handler);
                handler = null;
            }
        }
    }
}