using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public static class Extension
    {
        public static bool Contains(this LayerMask layerMask, int layer)
        {
            return (layerMask.value & 1 << layer) > 0;
        }

        public static void GetBits(this LayerMask layerMask, List<int> list)
        {
            for (var i = 0; i < 32; i++)
            {
                if ((layerMask.value & 1 << i) > 0)
                {
                    list.Add(i);
                }
            }
        }

        public static int[] GetBits(this LayerMask layerMask)
        {
            var bits = new List<int>();
            layerMask.GetBits(bits);
            return bits.ToArray();
        }

        public static Vector3 RelativeTo(this Vector3 value, Transform transform, Vector3 up)
        {
            return RelativeTo(value, transform.rotation, up);
        }
        
        public static Vector3 RelativeTo(this Vector3 value, Quaternion quaternion, Vector3 up)
        {
            var forward = Vector3.ProjectOnPlane(quaternion * Vector3.forward, up);
            if (Math.IsZero(forward))
            {
                forward = Vector3.ProjectOnPlane(quaternion * Vector3.up, up);
            }

            var rotation = Quaternion.LookRotation(forward, up);
            return rotation * value;
        }
        
        public static Quaternion ProjectTo(this Quaternion rotation, Vector3 up)
        {
            var forward = rotation * Vector3.forward;
            forward = Vector3.ProjectOnPlane(forward, up);
            if (Math.IsZero(forward))
            {
                rotation = Quaternion.identity;
            }
            else
            {
                rotation = Quaternion.LookRotation(forward, up);
            }
            
            return rotation;
        }

        public static void SetActive(this MonoBehaviour behaviour, bool value)
        {
            behaviour.gameObject.SetActive(value);
        }
        
        public static void Destroy(this MonoBehaviour behaviour)
        {
            Object.Destroy(behaviour.gameObject);
        }
    }
}
