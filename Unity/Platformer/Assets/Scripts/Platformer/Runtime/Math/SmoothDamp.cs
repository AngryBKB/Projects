using System;
using UnityEngine;

namespace Platformer
{
    [Serializable]
    public struct SmoothDamp
    {
        [SerializeField]
        public float time;

        [NonSerialized]
        public float current;
        
        [NonSerialized]
        public float target;

        [NonSerialized]
        public float velocity;

        public void Smooth()
        {
            current = Mathf.SmoothDamp(current, target, ref velocity, time);
        }

        public void Sync()
        {
            current = target;
        }
    }
}