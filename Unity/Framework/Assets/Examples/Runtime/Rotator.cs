using UnityEngine;

namespace Examples
{
    public class Rotator : MonoBehaviour
    {
        public Vector3 rotate;
        
        private void Awake()
        {
            transform.localRotation = Quaternion.Euler(rotate);
        }
    }
}