using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode.Pong
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerPong : NetworkTransformPlayer
    {
        public float speed = 30;
        
        private Rigidbody2D rigidbody2d;

        protected override void Awake()
        {
            base.Awake();
            rigidbody2d = GetComponent<Rigidbody2D>();
        }

        // need to use FixedUpdate for rigidbody
        private void FixedUpdate()
        {
            // only let the local player control the racket.
            // don't control other player's rackets
            if (isLocalPlayer)
            {
                rigidbody2d.velocity = new Vector2(0, Input.GetAxis("Vertical") * (speed * Time.fixedDeltaTime));
            }
        }
        
        [TargetRpc]
        public override void Teleport(Vector3 position)
        {
            base.Teleport(position);
        }
    }
}