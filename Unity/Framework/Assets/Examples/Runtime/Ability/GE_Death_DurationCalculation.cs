using System.Collections.Generic;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/MagnitudeCalculation/GE_Death_DurationCalculation", fileName = nameof(GE_Death_DurationCalculation))]
    public class GE_Death_DurationCalculation : GameplayModMagnitudeCalculation
    {
        private static readonly Statics statics;

        static GE_Death_DurationCalculation()
        {
            statics = Statics.Create();
        }
        
        public override void GetAttributeCaptureDefinitions(List<GameplayEffectAttributeCaptureDefinition> outCaptureDefinitions)
        {
            base.GetAttributeCaptureDefinitions(outCaptureDefinitions);
            outCaptureDefinitions.Add(statics.expDefinition);
        }
        
        public override float CalculateBaseMagnitude(GameplayEffectSpec spec)
        {
            var time = spec.GetSetByCallerTagMagnitude(RPGGameplayTags.Status_Death);
            if (time > 0)
            {
                return time;
            }
            
            GetCapturedAttributeMagnitude(spec, statics.expDefinition, AggregatorEvaluateParameters.empty, out var exp);
            var lv = RPGSystemGlobals.Get().ExpToLevel(exp);
            return 4 + lv * 2;
        }
        
        public struct Statics
        {
            public GameplayEffectAttributeCaptureDefinition expDefinition;

            public static Statics Create()
            {
                var statics = new Statics();
                var exp = RPGAttributeSet.GetExpAttribute();
                statics.expDefinition = new GameplayEffectAttributeCaptureDefinition(exp, GameplayEffectAttributeCaptureSource.Target, false);

                return statics;
            }
        }
    }
}