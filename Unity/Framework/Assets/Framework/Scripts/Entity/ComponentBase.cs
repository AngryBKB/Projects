namespace Framework.Entity
{
    public abstract class ComponentBase : ObjectBase
    {
        public Entity entity { get; internal set; }
        public bool enalbe { get; private set; }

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
                EventSystem.current.Enable(this);
            }
            else
            {
                EventSystem.current.Disable(this);
            }
        }
        
        internal override void Destroy()
        {
            entity = null;
            base.Destroy();
        }
    }
}