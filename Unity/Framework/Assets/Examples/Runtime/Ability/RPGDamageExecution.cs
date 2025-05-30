using System.Collections.Generic;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/ExecutionCalculations/RPGDamageExecution", fileName = nameof(RPGDamageExecution))]
    public class RPGDamageExecution : GameplayEffectExecutionCalculation
    {
        private static readonly Statics statics;

        static RPGDamageExecution()
        {
            statics = Statics.Create();
        }
        
        public override void GetAttributeCaptureDefinitions(List<GameplayEffectAttributeCaptureDefinition> outCaptureDefinitions)
        {
            base.GetAttributeCaptureDefinitions(outCaptureDefinitions);
            outCaptureDefinitions.Add(statics.attackDamageDefinition);
        }

        public override void Execute(in GameplayEffectCustomExecutionParameters parameters, out GameplayEffectCustomExecutionOutput outExecutionOutput)
        {
            outExecutionOutput = new GameplayEffectCustomExecutionOutput();
            
            var spec = parameters.GetOwningSpec();
            spec.dynamicAssetTags.AddTag(RPGGameplayTags.Damage_Physical);

            // Gather the tags from the source and target as that can affect which buffs should be used
            var sourceTags = spec.capturedSourceTags.GetAggregatedTags();
            var targetTags = spec.capturedTargetTags.GetAggregatedTags();

            var evaluationParameters = new AggregatorEvaluateParameters(sourceTags, targetTags);
            
            parameters.AttemptCalculateCapturedAttributeMagnitude(statics.attackDamageDefinition, evaluationParameters, out var attackDamage);

            if (attackDamage > 0)
            {
                var evaluatedData = new GameplayModifierEvaluatedData(RPGAttributeSet.GetDamageAttribute(), GameplayModOp.Add, attackDamage);
                outExecutionOutput.AddOutputModifier(in evaluatedData);
            }
        }

        public struct Statics
        {
            public GameplayEffectAttributeCaptureDefinition attackDamageDefinition;

            public static Statics Create()
            {
                var statics = new Statics();
                var attackDamage = RPGAttributeSet.GetAttackDamageAttribute();
                statics.attackDamageDefinition = new GameplayEffectAttributeCaptureDefinition(attackDamage, GameplayEffectAttributeCaptureSource.Source, false);

                return statics;
            }
        }
    }
}