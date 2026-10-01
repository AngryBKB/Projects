using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    [DefaultExecutionOrder(-999)]
    public class DestroyComponentsRuntime : MonoBehaviour
    {
        [SerializeField]
        private List<Behaviour> behaviours;

        private void Awake()
        {
            if (GameApplication.hasInstance)
            {
                foreach (var behaviour in behaviours)
                {
                    if (behaviour != null)
                    {
                       DestroyImmediate(behaviour);
                    }
                }
            }

            DestroyImmediate(this);
        }
    }
}