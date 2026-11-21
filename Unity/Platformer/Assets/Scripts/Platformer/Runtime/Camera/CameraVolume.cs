using System.Collections.Generic;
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

        // 引用计数：同一 collider 重复 Enter（enable/disable 循环）只加一次，
        // 目标在体内被销毁、或 Volume 自身销毁（OnDestroy）时都能正确回退
        private readonly HashSet<Collider> insideColliders = new HashSet<Collider>();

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
                    if (target != null && insideColliders.Add(other))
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
                    if (target != null && insideColliders.Remove(other))
                    {
                        target.SetPriority(target.GetPriority() - boostAmount);
                    }

                    break;
            }

            base.OnTriggerExit(other);
        }

        // 触发体自身被销毁时对称回退优先级 boost
        protected virtual void OnDestroy()
        {
            if (target != null && insideColliders.Count > 0)
            {
                target.SetPriority(target.GetPriority() - boostAmount * insideColliders.Count);
            }

            insideColliders.Clear();
        }
    }
}
