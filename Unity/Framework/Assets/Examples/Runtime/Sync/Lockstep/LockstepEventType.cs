namespace Examples.Lockstep
{
    public struct LockstepStartEvent
    {
    
    }
    
    public struct LockstepSpawnUnitEvent
    {
        public Unit unit;
        
        public LockstepSpawnUnitEvent(Unit unit)
        {
            this.unit = unit;
        }
    }
    
    public struct LockstepDestroyUnitEvent
    {
        public Unit unit;
        
        public LockstepDestroyUnitEvent(Unit unit)
        {
            this.unit = unit;
        }
    }
}