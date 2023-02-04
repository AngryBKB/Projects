using System;
using UnityEngine;

namespace Platformer
{
    [Serializable]
    public class PathMovementElement
    {
        public PathMovementLerpType lerpType;
        public Vector3 position;
        public float moveSpeed;
        public Vector3 moveRotation;
        public float delay;
    
        [NonSerialized]
        public Vector3 worldPosition;
    }
}
