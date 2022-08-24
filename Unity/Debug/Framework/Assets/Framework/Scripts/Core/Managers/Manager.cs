
using UnityEngine;

namespace Framework.Core
{
    public class Manager : MonoBehaviour
    {
        public virtual void Awake()
        {
            
        }

        public virtual void Start()
        {
        }

        public virtual void Update()
        {
        }

        public virtual void Dispose()
        {
            
        }

        public virtual void OnDestroy()
        {
            Dispose();
        }
    }
}