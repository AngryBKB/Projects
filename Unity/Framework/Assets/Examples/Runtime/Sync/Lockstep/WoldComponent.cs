using Framework.ECS;

namespace Examples.Lockstep
{
    public abstract class WorldComponent : ComponentBase, IAwakeSystem
    {
        public LockstepWorld world { get; private set; }

        public virtual void Awake()
        {
            world = (LockstepWorld) entity;
        }
        
        public virtual void Tick()
        {
            
        }
    }
}