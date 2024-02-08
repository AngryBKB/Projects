using System;
using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [Serializable]
    public struct ScalableFloat
    {
        public float value;
        public AnimationCurve curve;

        public float GetValueAtLevel(int level)
        {
            if (curve != null)
            {
                var keys = curve.keys;
                if (keys != null && keys.Length > 1)
                {
                    return curve.Evaluate(level);
                }
            }

            return value;
        }
    }
    
    [Serializable]
    public struct SetByCallerFloat
    {
        public string name;
        public GameplayTag tag;
    }

    [Serializable]
    public struct AttributeBasedFloat
    {
        
    }
}