using UnityEngine;

namespace Platformer.Example
{
    public class RotateMovement : MonoBehaviour
    {
        [SerializeField]
        private Space space;
        
        [SerializeField]
        private Vector3 rotation;

        private Transform cachedTransform;

        private void Start()
        {
            cachedTransform = transform;
        }

        private void Update()
        {
            cachedTransform.Rotate(rotation * Time.deltaTime, space);
        }
    }
}