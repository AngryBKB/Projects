namespace Framework.Entity
{
    public class ObjectBase
    {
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