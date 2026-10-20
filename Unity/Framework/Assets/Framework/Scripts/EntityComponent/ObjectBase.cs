namespace Framework.EntityComponent
{
    public class ObjectBase
    {
        private string n;
        public virtual string name
        {
            get
            {
                return n;
            }
            set
            {
                n = value;
            }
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

        public ObjectBase(string n)
        {
            this.n = n;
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
            if (component == null)
            {
                return;
            }
            
            EntitySystem.current.Destroy(component);
        }

        internal virtual void Destroy()
        {
            instanceId = 0;
        }

        public override string ToString()
        {
            return name;
        }
    }
}