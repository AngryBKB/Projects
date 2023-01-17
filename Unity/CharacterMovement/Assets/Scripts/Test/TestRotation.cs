using UnityEngine;

namespace Test
{
    public class TestRotation : MonoBehaviour
    {
        public Transform target;

        private void Update()
        {
            var direction = target.position - transform.position;
            var a = Vector3.Cross(direction, -direction);
            Debug.LogError(a);
            transform.rotation = Quaternion.LookRotation(direction, -direction);
        }
    }
}