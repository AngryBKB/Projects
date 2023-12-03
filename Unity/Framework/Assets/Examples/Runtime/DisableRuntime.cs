using UnityEngine;

namespace Examples
{
    public class DisableRuntime : MonoBehaviour
    {
        private void Awake()
        {
            gameObject.SetActive(false);
        }
    }
}