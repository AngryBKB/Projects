namespace Examples.Lockstep
{
    public class UnitLifeTimeComponent : UnitComponent
    {
        private LFloat lifeTime;

        public void SetLifeTime(LFloat newLifeTime)
        {
            lifeTime = newLifeTime;
        }
        
        public override void Tick()
        {
            lifeTime -= unit.world.deltaTime;
            if (lifeTime <= LFloat.zero)
            {
                var world = (LockstepWorld) unit.world;
                world.DestroyUnit(unit);
            }
        }
    }
}