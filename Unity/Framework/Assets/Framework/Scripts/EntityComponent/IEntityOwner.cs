namespace Framework.EntityComponent
{
    public interface IEntityOwner
    {
        Entity GetEntity();
        T GetComponent<T>();
        T GetComponentInParent<T>();
        T AddComponent<T>() where T : ComponentBase, new();
    }
    
    public static class EntityOwnerEx
    {
        public static Entity GetEntity(this object obj)
        {
            if (obj is IEntityOwner entityOwner)
            {
                return entityOwner.GetEntity();
            }
            
            return null;
        }

        public static Entity GetEntityParent(this object obj)
        {
            if (obj is IEntityOwner entityOwner)
            {
                var entity = entityOwner.GetEntity();
                if (entity != null)
                {
                    return entity.parent;
                }
            }
            
            return null;
        }

        public static T GetComponent<T>(this object obj)
        {
            if (obj is IEntityOwner entityOwner)
            {
                return entityOwner.GetComponent<T>();
            }

            return default;
        }
        
        public static T GetComponentInParent<T>(this object obj)
        {
            if (obj is IEntityOwner entityOwner)
            {
                return entityOwner.GetComponentInParent<T>();
            }

            return default;
        }
        
        public static T AddComponent<T>(this object obj) where T : ComponentBase, new()
        {
            if (obj is IEntityOwner entityOwner)
            {
                return entityOwner.AddComponent<T>();
            }

            return default;
        }
    }
}