namespace Framework.Core.Game
{
    public static class GlobalEvent
    {
        private static readonly EventBus eventBus = new EventBus();
        
        public static Subscription<T> Subscribe<T>(EventHandler<T> handler) where T : IEvent
        {
            return eventBus.Subscribe(handler);
        }
        
        public static void Unsubscribe<T>(EventHandler<T> handler) where T : IEvent
        {
            eventBus.Unsubscribe(handler);
        }
        
        public static void Publish<T>(in T arg) where T : IEvent
        {
            eventBus.Publish(arg);
        }
        
        public static void Clear<T>() where T : IEvent
        {
            eventBus.Clear<T>();
        }
        
        public static void ClearAll()
        {
            eventBus.ClearAll();
        }
        
        public static void Dispose()
        {
            eventBus.Dispose();
        }
    }
}