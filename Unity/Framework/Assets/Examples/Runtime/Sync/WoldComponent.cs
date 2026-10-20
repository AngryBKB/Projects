using Framework.EntityComponent;

namespace Examples
{
    public abstract class WorldComponent : ComponentBase, IAwakeSystem
    {
        public SyncWorld world { get; private set; }

        public virtual void Awake()
        {
            world = (SyncWorld) entity;
        }
        
        public virtual void Tick()
        {
            
        }
    }
}