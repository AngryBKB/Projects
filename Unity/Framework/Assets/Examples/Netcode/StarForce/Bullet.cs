using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode.StarForce
{
    public class Bullet : NetworkBehaviour
    {
        public float speed = 3;
        public float attack = 1;
        
        public void Hit()
        {
            Despawn();
        }
        
        [Server(propertyName = nameof(networkManager))]
        public void Update()
        {
            transform.position += Vector3.up * (speed * Time.deltaTime);

            if (transform.position.y >= 14)
            {
                Despawn();
            }
        }
    }
}