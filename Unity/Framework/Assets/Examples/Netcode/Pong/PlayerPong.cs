using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode.Pong
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerPong : NetworkPlayerControllerPhysics2D
    {
        // need to use FixedUpdate for rigidbody
        protected override void Move()
        {
            // only let the local player control the racket.
            // don't control other player's rackets
            cachedRigidbody2D.velocity = new Vector2(0, Input.GetAxis("Vertical") * speed);
        }
        
        [TargetRpc]
        public override void Teleport(Vector3 position)
        {
            base.Teleport(position);
        }
    }
}