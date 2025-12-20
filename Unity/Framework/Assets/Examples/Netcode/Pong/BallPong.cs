using Framework.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Examples.Netcode.Pong
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class BallPong : NetworkBehaviour
    {
        public float speed = 30;
        
        private Rigidbody2D rigidbody2d;

        private void Awake()
        {
            rigidbody2d = GetComponent<Rigidbody2D>();
        }

        protected override void OnStartServer()
        {
            base.OnStartServer();

            // only simulate ball physics on server
            rigidbody2d.simulated = true;
            if (gameObject.TryGetComponent(out Collider2D col))
            {
                col.enabled = true;
            }

            // Serve the ball from left player
            var x = Random.Range(0, 100) < 50 ? -1 : 1;
            var y = Random.Range(-1f, 1f);
            rigidbody2d.velocity = new Vector2(x, y).normalized * speed;
        }

        protected override void OnStartClient()
        {
            base.OnStartClient();

            if (!isServer)
            {
                rigidbody2d.simulated = false;
                if (gameObject.TryGetComponent(out Collider2D col))
                {
                    col.enabled = false;
                }
            }
        }

        private static float HitFactor(Vector2 ballPos, Vector2 racketPos, float racketHeight)
        {
            // ascii art:
            // ||  1 <- at the top of the racket
            // ||
            // ||  0 <- at the middle of the racket
            // ||
            // || -1 <- at the bottom of the racket
            return (ballPos.y - racketPos.y) / racketHeight;
        }

        // only call this on server
        [Server(propertyName = nameof(networkManager))]
        private void OnCollisionEnter2D(Collision2D collision2D)
        {
            // Note: 'col' holds the collision information. If the
            // Ball collided with a racket, then:
            //   col.gameObject is the racket
            //   col.transform.position is the racket's position
            //   col.collider is the racket's collider

            // did we hit a racket? then we need to calculate the hit factor
            if (collision2D.gameObject.TryGetComponent(out PlayerPong _))
            {
                // Calculate y direction via hit Factor
                var y = HitFactor(transform.position, collision2D.transform.position, collision2D.collider.bounds.size.y);

                // Calculate x direction via opposite collision
                float x = collision2D.relativeVelocity.x > 0 ? 1 : -1;

                // Calculate direction, make length=1 via .normalized
                var dir = new Vector2(x, y).normalized;

                // Set Velocity with dir * speed
                rigidbody2d.velocity = dir * speed;
            }
        }
    }
}