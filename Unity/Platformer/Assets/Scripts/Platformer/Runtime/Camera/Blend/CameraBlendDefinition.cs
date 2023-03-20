using System;
using UnityEngine;

namespace Platformer
{
    [Serializable]
    public struct CameraBlendDefinition
    {
        [SerializeField]
        private LerpDefinition lerpDefinition;
        
        public CameraBlendDefinition(LerpMethod lerpMethod, float duration, AnimationCurve curve = null)
        {
            lerpDefinition = new LerpDefinition(lerpMethod, duration, curve);
        }

        public float GetDuration()
        {
            return lerpDefinition.GetDuration();
        }

        public AnimationCurve GetCurve()
        {
            return lerpDefinition.GetCurve();
        }
    }
}