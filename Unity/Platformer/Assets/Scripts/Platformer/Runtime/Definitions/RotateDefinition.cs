using System;
using UnityEngine;

namespace Platformer
{
    [Serializable]
    public struct RotateDefinition
    {
        [SerializeField]
        private Space space;

        [SerializeField]
        private Vector3 rotation;
        
        public Quaternion Rotate(Quaternion target)
        {
            return RotateInternal(target, Quaternion.Euler(rotation));
        }

        public Quaternion Rotate(Quaternion target, float deltaTime)
        {
            return RotateInternal(target, Quaternion.Euler(rotation * deltaTime));
        }

        public Quaternion Lerp(Quaternion target, float t)
        {
            var r = Vector3.LerpUnclamped(Vector3.zero, rotation, t);
            return RotateInternal(target, Quaternion.Euler(r));
        }
        
        public Quaternion Lerp(Quaternion target, float t, Vector3 from)
        {
            var r = Vector3.LerpUnclamped(from, rotation, t);
            return RotateInternal(target, Quaternion.Euler(r));
        }

        private Quaternion RotateInternal(Quaternion target, Quaternion value)
        {
            if (space == Space.Self)
            {
                target *= value;
            }
            else if (space == Space.World)
            {
                target = value * target;
            }
            
            return target;
        }
    }
}