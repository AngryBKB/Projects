using UnityEngine;

namespace Examples
{
    public class RotateMovement : MonoBehaviour
    {
        [SerializeField]
        private Space space = Space.Self;
        
        [SerializeField]
        private Vector3 rotateSpeed;
        
        private Transform cachedTransform;

        private void Awake()
        {
            cachedTransform = transform;
        }

        protected virtual void Update()
        {
            cachedTransform.Rotate(rotateSpeed * Time.deltaTime, space);
        }
    }
}