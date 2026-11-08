using Framework.Logger;

namespace Framework.EntityComponent
{
    public abstract class ComponentBase : ObjectBase
    {
        public Entity entity { get; internal set; }

        public override string name
        {
            get
            {
                return entity != null ? entity.name : null;
            }
            set
            {
                if (entity != null)
                {
                    entity.name = value;
                }
            }
        }

        public bool enabled { get; private set; }

        internal ComponentState componentState = ComponentState.None;

        protected ComponentBase()
        {
            enabled = true;
        }

        public void SetEnable(bool value)
        {
            if (componentState == ComponentState.Destroyed || entity == null || entity.IsDead())
            {
                Log.ErrorFormat("SetEnable on destroyed component {0}", this);
                return;
            }

            enabled = value;
            if (enabled)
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
            if (entity == null)
            {
                return default;
            }

            return entity.AddComponent<T>();
        }

        public T GetComponent<T>()
        {
            if (entity == null)
            {
                return default;
            }

            return entity.GetComponent<T>();
        }

        internal bool CanTick()
        {
            return enabled && componentState == ComponentState.Enabled && IsOwnerActive();
        }

        internal bool IsOwnerActive()
        {
            return entity != null && entity.active && !entity.IsDead();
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