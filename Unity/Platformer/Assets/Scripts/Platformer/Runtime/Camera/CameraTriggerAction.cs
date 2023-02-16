using UnityEngine;

namespace Platformer
{
    public class CameraTriggerAction : Volume
    {
        [SerializeField]
        private GameCamera target;

        [SerializeField]
        private LayerMask targetLayer;
        
        [SerializeField]
        private CameraTriggerMethod triggerMethod;
        
        [SerializeField]
        public int boostAmount = 999;
        
        protected override void OnTriggerEnter(Collider other)
        {
            base.OnTriggerEnter(other);
            if (!targetLayer.Contains(other.gameObject.layer))
            {
                return;
            }
            
            switch (triggerMethod)
            {
                case CameraTriggerMethod.PriorityBoost:
                    if (target != null)
                    {
                        target.SetPriority(target.GetPriority() + boostAmount);
                    }

                    break;
            }
        }

        protected override void OnTriggerExit(Collider other)
        {
            base.OnTriggerExit(other);
            if (!targetLayer.Contains(other.gameObject.layer))
            {
                return;
            }

            switch (triggerMethod)
            {
                case CameraTriggerMethod.PriorityBoost:
                    if (target != null)
                    {
                        target.SetPriority(target.GetPriority() - boostAmount);
                    }

                    break;
            }
        }
    }
    
    public enum CameraTriggerMethod
    {
        PriorityBoost,
    }
}