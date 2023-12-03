using UnityEngine;

namespace Examples
{
    public class DisableComponentRuntime : MonoBehaviour
    {
        [SerializeField]
        private Behaviour behaviour;

        private void Awake()
        {
            behaviour.enabled = false;
        }
    }
}