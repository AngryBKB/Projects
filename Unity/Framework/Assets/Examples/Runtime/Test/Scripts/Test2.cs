using UnityEngine;

namespace Examples
{
    public class Test2 : MonoBehaviour
    {
        private void OnEnable()
        {
            Debug.LogError("test2 enable");
        }

        private void OnDisable()
        {
            Debug.LogError("test2 disable");
        }
    }
}