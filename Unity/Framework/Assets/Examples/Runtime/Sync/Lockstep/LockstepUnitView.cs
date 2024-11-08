namespace Examples.Lockstep
{
    public class LockstepUnitView : UnitView
    {
        public override void OnCreate(Unit u)
        {
            base.OnCreate(u);
            if (unit.isLocalPlayer)
            {
                gameObject.AddComponent<PlayerInputComponent>();
            }
        }
    }
}