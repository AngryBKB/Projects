namespace Framework.ECS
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
        
        internal override void Destroy()
        {
            entity = null;
            base.Destroy();
        }
    }
}