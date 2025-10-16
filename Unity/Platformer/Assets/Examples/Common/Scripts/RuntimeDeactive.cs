using UnityEngine;

namespace Platformer.Example
{
    public class RuntimeDeactive : MonoBehaviour
    {
        public static bool valid;
        
        private void Awake()
        {
            if (valid)
            {
                gameObject.SetActive(false);
            }
        }
    }
}