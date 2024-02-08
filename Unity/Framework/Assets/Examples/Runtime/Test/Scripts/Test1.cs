using Framework.Property;
using UnityEngine;

namespace Examples
{
    public class Test1 : MonoBehaviour
    {
        [Range(0, 5)]
        public int a = 1;
        
        [ShowIf(field = nameof(a), value = 2, method = ShowIfAttribute.CompareMethod.Less | ShowIfAttribute.CompareMethod.Equal)]
        public int b = 2;

        private void Awake()
        {
            Debug.LogError("awake");
            enabled = false;
        }

        private void OnEnable()
        {
            Debug.LogError("enable");
        }

        private void OnDisable()
        {
            //transform.parent.gameObject.SetActive(true);
            //transform.SetParent(null);
            Debug.LogError("disable");
        }
    }
}