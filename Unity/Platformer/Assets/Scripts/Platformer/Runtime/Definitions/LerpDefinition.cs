using System;
using UnityEngine;

namespace Platformer
{
    [Serializable]
    public struct LerpDefinition
    {
        [SerializeField]
        private LerpMethod method;

        [SerializeField, Min(0)]
        private float duration;

        [SerializeField]
        private AnimationCurve curve;
        
        public LerpDefinition(LerpMethod method, float duration, AnimationCurve curve = null)
        {
            this.method = method;
            this.duration = duration;
            this.curve = curve;
        }
        
        public float GetDuration()
        {
            return method == LerpMethod.Cut ? 0 : duration;
        }
        
        public AnimationCurve GetCurve()
        {
            if (method == LerpMethod.Custom)
            {
                if (curve == null)
                {
                    return LerpCurve.defaultCurve;
                }

                return curve;
            }

            return LerpCurve.Get(method);
        }
        
        public float GetWeight(float time)
        {
            if (method == LerpMethod.Cut || duration <= 0)
            {
                return 1;
            }

            
            return GetCurve().Evaluate(Mathf.Clamp01(time / duration));
        }
    }
}