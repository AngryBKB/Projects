using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class DeactiveRuntime : MonoBehaviour
    {
        private void Awake()
        {
            if (GameApplication.hasInstance)
            {
                gameObject.SetActive(false);
            }
        }
    }
}