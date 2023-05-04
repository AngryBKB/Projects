using UnityEngine;

namespace Platformer.Example
{
    public class RotateMovement : MonoBehaviour
    {
        [SerializeField]
        private Space space = Space.World;
        
        [SerializeField]
        private Vector3 axis = Vector3.up;

        [SerializeField]
        private float angle = 90;

        private Transform cachedTransform;

        private void Start()
        {
            cachedTransform = transform;
        }

        private void Update()
        {
            cachedTransform.Rotate(axis, angle * Time.deltaTime, space);
        }
    }
}