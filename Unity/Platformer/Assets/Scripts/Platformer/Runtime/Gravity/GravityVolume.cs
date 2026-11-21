using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public abstract class GravityVolume : Volume
    {
        [SerializeField]
        protected float strength = 9.81f;

        private readonly List<Gravity> registeredGravities = new List<Gravity>();

        public virtual Vector3 GetGravity(Vector3 position, Quaternion rotation)
        {
            return Vector3.zero;
        }

        public virtual float GetGravityStrength(Vector3 position, Quaternion rotation)
        {
            return strength;
        }

        public virtual Vector3 GetGravityDirection(Vector3 position, Quaternion rotation)
        {
            return Vector3.zero;
        }

        protected override void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Gravity gravity))
            {
                gravity.Register(this);
                registeredGravities.Add(gravity);
            }
        }

        protected override void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out Gravity gravity))
            {
                gravity.Unregister(this);
                registeredGravities.Remove(gravity);
            }
        }

        // 触发体自身被销毁时 OnTriggerExit 不会触发，这里对称注销，
        // 避免 Gravity 每帧迭代已销毁的 volume 引用（MissingReferenceException）
        protected virtual void OnDestroy()
        {
            for (var i = 0; i < registeredGravities.Count; i++)
            {
                registeredGravities[i].Unregister(this);
            }

            registeredGravities.Clear();
        }
    }
}
