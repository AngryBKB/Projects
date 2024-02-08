using UnityEngine;

namespace Examples.StateSync
{
    public class StateSyncUnitView : UnitView
    {
        protected override void HandlePlayerInput()
        {
            var u = (StateSyncUnit)unit;
            var m = new LVector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            if (m != LVector2.zero || u.lastCommand != null && m != u.lastCommand.move)
            {
                u.SetLocalCommandMove(m);
            }

            if (Input.GetKey(KeyCode.LeftShift))
            {
                u.SetLocalCommandSprint(true);
            }
        }
    }
}