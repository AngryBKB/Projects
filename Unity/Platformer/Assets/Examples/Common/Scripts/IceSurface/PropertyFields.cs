using System;
using UnityEngine;

namespace Platformer.Example
{
    [Serializable]
    public struct PropertyFields
    {
        [Min(0)]
        public float maxSpeed;
        
        [Min(0)]
        public float maxAcceleration;
        
        [Min(0)]
        public float deceleration;
        
        [Min(0)]
        public float friction;
    }
}