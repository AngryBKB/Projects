using System;
using UnityEngine;

namespace Platformer
{
    [Serializable]
    public class PathMovementElement
    {
        public LerpDefinition definition;

        public Vector3 position;

        public Vector3 rotation;

        [Min(0)]
        public float delay;

        [NonSerialized]
        public Vector3 worldPosition;

        [NonSerialized]
        public Quaternion worldRotation;
    }
}
