using UnityEngine;

namespace Examples.Lockstep
{
    public class LockstepUnitView : UnitView
    {
        protected override UnitViewMover RequireMover()
        {
            return gameObject.AddComponent<UnitViewProxyMover>();
        }

        protected override void HandlePlayerInput()
        {
            var x = Input.GetAxis("Horizontal");
            var y = Input.GetAxis("Vertical");

            var u = (LockstepUnit)unit;
            u.SetLocalCommandMove(new LVector2(x, y));
                
            if (Input.GetKey(KeyCode.LeftShift))
            {
                u.SetLocalCommandSprint(true);
            }
        }
    }
}