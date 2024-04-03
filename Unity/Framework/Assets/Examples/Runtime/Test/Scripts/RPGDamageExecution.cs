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
        
        protected override void OnEnable()
        {
            base.OnEnable();
            AddAttributeCaptureDefinition(statics.attackPowerDefinition);
            AddAttributeCaptureDefinition(statics.defensePowerDefinition);
            //AddAttributeCaptureDefinition(rpgDamageStatics.healthDefinition);
        }

        public override void Execute(in GameplayEffectCustomExecutionParameters parameters, out GameplayEffectCustomExecutionOutput outExecutionOutput)
        {
            outExecutionOutput = new GameplayEffectCustomExecutionOutput();
            
            var spec = parameters.GetOwningSpec();

            // Gather the tags from the source and target as that can affect which buffs should be used
            var sourceTags = spec.capturedSourceTags.GetAggregatedTags();
            var targetTags = spec.capturedTargetTags.GetAggregatedTags();

            var evaluationParameters = new AggregatorEvaluateParameters(sourceTags, targetTags);
            
            parameters.AttemptCalculateCapturedAttributeMagnitude(statics.defensePowerDefinition, evaluationParameters, out var defensePower);
            // if (defensePower == 0.0f)
            // {
            //     defensePower = 1.0f;
            // }

            parameters.AttemptCalculateCapturedAttributeMagnitude(statics.attackPowerDefinition, evaluationParameters, out var attackPower);
            //parameters.AttemptCalculateCapturedAttributeMagnitude(rpgDamageStatics.healthDefinition, evaluationParameters, out var health);

            var defense = 20 / (20 + defensePower);
            var damageDone = attackPower * defense;
            if (damageDone > 0)
            {
                var evaluatedData = new GameplayModifierEvaluatedData(RPGAttributeSet.GetHealthAttribute(), GameplayModOp.Add, -damageDone);
                outExecutionOutput.AddOutputModifier(in evaluatedData);
            }
        }

        public struct Statics
        {
            public GameplayEffectAttributeCaptureDefinition attackPowerDefinition;
            public GameplayEffectAttributeCaptureDefinition defensePowerDefinition;

            public static Statics Create()
            {
                var statics = new Statics();
                var attackPower = RPGAttributeSet.GetAttackPowerAttribute();
                statics.attackPowerDefinition = new GameplayEffectAttributeCaptureDefinition(attackPower, GameplayEffectAttributeCaptureSource.Source, false);

                var defensePower = RPGAttributeSet.GetDefensePowerAttribute();
                statics.defensePowerDefinition = new GameplayEffectAttributeCaptureDefinition(defensePower, GameplayEffectAttributeCaptureSource.Target, false);

                return statics;
            }
        }
    }
}