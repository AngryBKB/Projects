using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/MagnitudeCalculation/GE_Death_DurationCalculation", fileName = nameof(GE_Death_DurationCalculation))]
    public class GE_Death_DurationCalculation : GameplayModMagnitudeCalculation
    {
        private static readonly GE_Death_Statics statics;
        private static readonly AggregatorEvaluateParameters evaluateParameters = new AggregatorEvaluateParameters();

        static GE_Death_DurationCalculation()
        {
            statics = GE_Death_Statics.Create();
        }
        
        protected override void OnEnable()
        {
            base.OnEnable();
            AddAttributeCaptureDefinition(statics.expDefinition);
        }
        
        public override float CalculateBaseMagnitude(GameplayEffectSpec spec)
        {
            GetCapturedAttributeMagnitude(spec, statics.expDefinition, in evaluateParameters, out var exp);
            var lv = RPGSystemGlobals.Get().ExpToLv(exp);
            return 10 + lv * 5;
        }
    }

    public struct GE_Death_Statics
    {
        public GameplayAttribute exp;
        public GameplayEffectAttributeCaptureDefinition expDefinition;

        public static GE_Death_Statics Create()
        {
            var statics = new GE_Death_Statics();
            statics.exp = RPGAttributeSet.GetExpAttribute();
            statics.expDefinition = new GameplayEffectAttributeCaptureDefinition(statics.exp, GameplayEffectAttributeCaptureSource.Target, false);

            return statics;
        }
    }
}