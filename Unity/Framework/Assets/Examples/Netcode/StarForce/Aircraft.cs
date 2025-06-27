using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode.StarForce
{
    public class Aircraft : NetworkBehaviour
    {
        [SerializeField]
        private Transform launchPoint;
        
        [SerializeField]
        private NetworkObject bullet;

        [SerializeField]
        private float launchInternal = 0.3f;

        [SerializeField]
        private float hp = 1;

        private float currHp;

        private float launchTimer;

        protected override void OnSpawn()
        {
            currHp = hp;
        }

        private void Update()
        {
            if (isServer)
            {
                LaunchBullet();
            }
        }

        private void LaunchBullet()
        {
            if (bullet == null)
            {
                return;
            }
            
            launchTimer += Time.deltaTime;
            if (launchTimer >= launchInternal)
            {
                launchTimer -= launchInternal;
                LaunchBulletInternal();
            }
        }

        private void LaunchBulletInternal()
        {
            var bulletObject = Instantiate(bullet);
            bulletObject.transform.SetPositionAndRotation(launchPoint.position, launchPoint.rotation);
            networkManager.Spawn(bulletObject);
        }
        
        public void HitDamage(float damage)
        {
            currHp -= damage;
        }
    }
}