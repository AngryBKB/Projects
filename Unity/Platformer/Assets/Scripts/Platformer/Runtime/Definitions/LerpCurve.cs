using UnityEngine;

namespace Platformer
{
    public static class LerpCurve
    {
        private static AnimationCurve[] lerpCurves;
        public static readonly AnimationCurve defaultCurve = AnimationCurve.Linear(0, 0, 1, 1);

        public static AnimationCurve Get(LerpMethod method)
        {
            CreateLerpCurves();
            return lerpCurves[(int)method];
        }
        
        private static void CreateLerpCurves()
        {
            if (lerpCurves != null)
            {
                return;
            }
            
            lerpCurves = new AnimationCurve[(int)LerpMethod.Custom];

            lerpCurves[(int)LerpMethod.Cut] = null;
            lerpCurves[(int)LerpMethod.EaseInOut] = AnimationCurve.EaseInOut(0f, 0f, 1, 1f);

            var animationCurve = AnimationCurve.Linear(0f, 0f, 1, 1f);
            var keys = animationCurve.keys;
            keys[0].outTangent = 1.4f;
            keys[1].inTangent = 0;
            animationCurve.keys = keys;
            lerpCurves[(int)LerpMethod.EaseIn] = animationCurve;

            animationCurve = AnimationCurve.Linear(0f, 0f, 1, 1f);
            keys = animationCurve.keys;
            keys[0].outTangent = 0;
            keys[1].inTangent = 1.4f;
            animationCurve.keys = keys;
            lerpCurves[(int)LerpMethod.EaseOut] = animationCurve;

            animationCurve = AnimationCurve.Linear(0f, 0f, 1, 1f);
            keys = animationCurve.keys;
            keys[0].outTangent = 0;
            keys[1].inTangent = 3f;
            animationCurve.keys = keys;
            lerpCurves[(int)LerpMethod.HardIn] = animationCurve;

            animationCurve = AnimationCurve.Linear(0f, 0f, 1, 1f);
            keys = animationCurve.keys;
            keys[0].outTangent = 3f;
            keys[1].inTangent = 0;
            animationCurve.keys = keys;
            lerpCurves[(int)LerpMethod.HardOut] = animationCurve;

            lerpCurves[(int)LerpMethod.Linear] = AnimationCurve.Linear(0f, 0f, 1, 1f);
        }
    }
}