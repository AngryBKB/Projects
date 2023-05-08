using BehaviorDesigner.Runtime;
using UnityEngine;

namespace Platformer
{
    public class BehaviorManagerTicker : MonoBehaviour
    {
        private BehaviorManager manager;

        private void Awake()
        {
            manager = GetComponent<BehaviorManager>();
            DontDestroyOnLoad(gameObject);
        }

        private void FixedUpdate()
        {
            if (manager.UpdateInterval == UpdateIntervalType.Manual)
            {
                manager.Tick();
            }
        }
    }
}