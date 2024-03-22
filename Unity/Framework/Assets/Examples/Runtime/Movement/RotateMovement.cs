using UnityEngine;

namespace Examples
{
    public class RotateMovement : MonoBehaviour
    {
        [SerializeField]
        private Vector3 rotateSpeed;

        [SerializeField]
        private Space space = Space.Self;
        
        private Transform cachedTransform;

        private void Awake()
        {
            cachedTransform = transform;
        }

        private void Update()
        {
            cachedTransform.Rotate(rotateSpeed * Time.deltaTime, space);
        }
    }
}