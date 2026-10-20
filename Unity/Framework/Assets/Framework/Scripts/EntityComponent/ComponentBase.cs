namespace Framework.EntityComponent
{
    public abstract class ComponentBase : ObjectBase
    {
        public Entity entity { get; internal set; }

        public override string name
        {
            get
            {
                return entity.name;
            }
            set
            {
                entity.name = value;
            }
        }

        public bool enalbe { get; private set; }

        internal ComponentState componentState = ComponentState.None;

        protected ComponentBase()
        {
            enalbe = true;
        }

        public void SetEnable(bool e)
        {
            if (enalbe == e)
            {
                return;
            }

            enalbe = e;
            if (enalbe)
            {
                EntitySystem.current.Enable(this);
            }
            else
            {
                EntitySystem.current.Disable(this);
            }
        }
        
        public T AddComponent<T>() where T : ComponentBase, new()
        {
            return entity.AddComponent<T>();
        }

        public T GetComponent<T>()
        {
            return entity.GetComponent<T>();
        }
        
        internal override void Destroy()
        {
            entity = null;
            base.Destroy();
        }

        public override string ToString()
        {
            return GetType().Name;
        }
    }
}