using Framework.Netcode;

namespace Examples
{
    public class NetcodeRotateMovement : RotateMovement
    {
        [Server]
        protected override void Update()
        {
            base.Update();
        }
    }
}