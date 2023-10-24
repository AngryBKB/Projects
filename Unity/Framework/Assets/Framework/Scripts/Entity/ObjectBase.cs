namespace Framework.Entity
{
    public class ObjectBase
    {
        public string name
        {
            get;
            private set;
        }
        
        public long instanceId
        {
            get;
            internal set;
        }

        public bool isDisposed
        {
            get
            {
                return instanceId == 0;
            }
        }

        public ObjectBase()
        {
            
        }

        public ObjectBase(string name)
        {
            this.name = name;
        }

        public static void Destroy(Entity entity)
        {
            EventSystem.current.Destroy(entity);
        }

        public static void Destroy(ComponentBase component)
        {
            EventSystem.current.Destroy(component);
        }

        internal virtual void Destroy()
        {
            instanceId = 0;
        }
    }
}