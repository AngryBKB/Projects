using Framework.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Examples.Netcode.StarForce
{
    public class Asteroid : NetworkBehaviour
    {
        [SerializeField]
        private float hp = 1;

        [SerializeField]
        private float attack = 1;
        
        [SerializeField]
        private float minSpeed = 1;

        [SerializeField]
        private float maxSpeed = 3;

        [SerializeField]
        private float angularMinSpeed = 1;
        
        [SerializeField]
        private float angularMaxSpeed = 3;

        [SerializeField]
        private GameObject destroyParticle;

        private float currHp;
        private float speed;
        private float angularSpeed;
        private Vector3 rotateSphere;

        protected override void OnSpawn()
        {
            currHp = hp;
            speed = Random.Range(minSpeed, maxSpeed);
            angularSpeed = Random.Range(angularMinSpeed, angularMaxSpeed);
            rotateSphere = Random.insideUnitSphere.normalized;
        }

        [Server(propertyName = nameof(networkManager))]
        private void Update()
        {
            var deltaTime = Time.deltaTime;
            transform.Translate(Vector3.down * (speed * deltaTime), Space.World);
            transform.Rotate(rotateSphere * (angularSpeed * deltaTime), Space.Self);

            if (transform.position.y <= -2)
            {
                networkObject.Despawn();
            }
        }

        [Server(propertyName = nameof(networkManager))]
        private void OnTriggerEnter(Collider other)
        {
            var go = other.gameObject;
            if (go.TryGetComponent(out Aircraft aircraft))
            {
                aircraft.HitDamage(attack);
                HitDamage(1);
            }
            else if (go.TryGetComponent(out Bullet bullet))
            {
                bullet.Hit();
                HitDamage(bullet.attack);
            }
        }

        private void HitDamage(float damage)
        {
            currHp -= damage;
            if (currHp <= 0)
            {
                networkObject.Despawn();
            }
        }

        private void OnDisable()
        {
            if (destroyParticle != null)
            {
                Instantiate(destroyParticle, transform.position, Quaternion.identity);
            }
        }
    }
}