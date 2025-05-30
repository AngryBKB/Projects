using UnityEngine;

namespace Examples
{
    public class ProjectileTest : MonoBehaviour
    {
        public ProjectileMovement prefab;
        public Transform target;
        public int projectileCount = 10;
        public Vector3 velocity = new Vector3(0, 0, 30);

        private void Start()
        {
            var per = 360f / projectileCount;
            var position = prefab.transform.position;
            for (var i = 0; i < projectileCount; i++)
            {
                var p1 = Instantiate(prefab);
                var rotation1 = Quaternion.Euler(0, i * per, 0);
                p1.InitTrackingTarget(target, rotation1 * velocity, 0, 1, 10, 10);
                p1.SetInitPosition(position);
                //p1.InitHomingTarget(target, rotation1 * v, 50, 10, 20);
                p1.Launch();
                p1.onHitEvent += p1.Destroy;
            }
            
            prefab.gameObject.SetActive(false);
        }
    }
}