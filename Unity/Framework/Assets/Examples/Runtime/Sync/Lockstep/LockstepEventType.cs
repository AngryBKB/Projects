using Framework.Core;

namespace Examples.Lockstep
{
    public struct LockstepStartEvent : IEvent
    {
    
    }
    
    public struct LockstepSpawnUnitEvent : IEvent
    {
        public Unit unit;
        
        public LockstepSpawnUnitEvent(Unit unit)
        {
            this.unit = unit;
        }
    }
    
    public struct LockstepDestroyUnitEvent : IEvent
    {
        public Unit unit;
        
        public LockstepDestroyUnitEvent(Unit unit)
        {
            this.unit = unit;
        }
    }
}