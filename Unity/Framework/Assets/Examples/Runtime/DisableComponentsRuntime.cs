using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    [DefaultExecutionOrder(-1000)]
    public class DisableComponentsRuntime : MonoBehaviour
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
                        behaviour.enabled = false;
                    }
                }
            }

            DestroyImmediate(this);
        }
    }
}