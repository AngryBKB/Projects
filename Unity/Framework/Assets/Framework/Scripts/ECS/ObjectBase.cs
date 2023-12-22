namespace Framework.ECS
{
    public class ObjectBase
    {
        public virtual string name
        {
            get;
            set;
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
            if (entity == null)
            {
                return;
            }
            
            EntitySystem.current.Destroy(entity);
        }

        public static void Destroy(ComponentBase component)
        {
            EntitySystem.current.Destroy(component);
        }

        internal virtual void Destroy()
        {
            instanceId = 0;
        }
    }
}