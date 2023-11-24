using UnityEngine;

namespace Platformer.Example
{
    public class RutimeDeactive : MonoBehaviour
    {
        private void Awake()
        {
            gameObject.SetActive(false);
        }
    }
}