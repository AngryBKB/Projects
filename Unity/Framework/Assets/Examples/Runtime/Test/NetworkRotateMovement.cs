using Framework.Netcode;

namespace Examples
{
    public class NetworkRotateMovement : RotateMovement
    {
        [Server]
        protected override void Update()
        {
            base.Update();
        }
    }
}