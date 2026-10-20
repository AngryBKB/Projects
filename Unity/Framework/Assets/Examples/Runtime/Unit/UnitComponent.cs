using Framework.EntityComponent;

namespace Examples
{
    public class UnitComponent : ComponentBase, IAwakeSystem
    {
        protected Unit unit;
        
        public void Awake()
        {
            unit = (Unit) entity;
        }

        public virtual void Tick()
        {
            
        }
    }
}