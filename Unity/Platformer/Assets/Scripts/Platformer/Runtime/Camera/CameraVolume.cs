using UnityEngine;

namespace Platformer
{
    public class CameraVolume : Volume
    {
        [SerializeField]
        private VirtualCamera target;

        [SerializeField]
        private LayerMask targetLayer;
        
        [SerializeField]
        private Method method;
        
        [SerializeField]
        public int boostAmount = 999;
        
        public enum Method
        {
            PriorityBoost,
        }

        protected override void OnTriggerEnter(Collider other)
        {
            base.OnTriggerEnter(other);
            if (!targetLayer.Contains(other.gameObject.layer))
            {
                return;
            }

            switch (method)
            {
                case Method.PriorityBoost:
                    if (target != null)
                    {
                        target.SetPriority(target.GetPriority() + boostAmount);
                    }

                    break;
            }
        }

        protected override void OnTriggerExit(Collider other)
        {
            if (!targetLayer.Contains(other.gameObject.layer))
            {
                return;
            }

            switch (method)
            {
                case Method.PriorityBoost:
                    if (target != null)
                    {
                        target.SetPriority(target.GetPriority() - boostAmount);
                    }

                    break;
            }
            
            base.OnTriggerExit(other);
        }
    }
}