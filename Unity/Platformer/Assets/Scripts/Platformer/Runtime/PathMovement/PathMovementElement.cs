using System;
using UnityEngine;

namespace Platformer
{
    [Serializable]
    public class PathMovementElement
    {
        public LerpDefinition lerp;

        public Vector3 position;
        
        public RotateDefinition rotate;

        [Min(0)]
        public float delay;

        [NonSerialized]
        public Vector3 worldPosition;

        [NonSerialized]
        public Quaternion worldRotation;
    }
}
