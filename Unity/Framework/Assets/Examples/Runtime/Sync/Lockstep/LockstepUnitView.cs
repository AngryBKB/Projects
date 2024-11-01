using Framework.Core;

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

        protected override UnitViewMover RequireMover()
        {
            return gameObject.RequireComponent<UnitViewProxyMover>();
        }
    }
}