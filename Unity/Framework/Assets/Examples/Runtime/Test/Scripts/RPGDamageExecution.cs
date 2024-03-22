using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/ExecutionCalculations/RPGDamageExecution", fileName = nameof(RPGDamageExecution))]
    public class RPGDamageExecution : GameplayEffectExecutionCalculation
    {
        private static readonly RPGDamageStatics rpgDamageStatics;

        static RPGDamageExecution()
        {
            rpgDamageStatics = RPGDamageStatics.Create();
        }
        
        protected override void OnEnable()
        {
            base.OnEnable();
            AddAttributeCaptureDefinition(rpgDamageStatics.attackPowerDefinition);
            AddAttributeCaptureDefinition(rpgDamageStatics.defensePowerDefinition);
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
            
            parameters.AttemptCalculateCapturedAttributeMagnitude(rpgDamageStatics.defensePowerDefinition, evaluationParameters, out var defensePower);
            // if (defensePower == 0.0f)
            // {
            //     defensePower = 1.0f;
            // }

            parameters.AttemptCalculateCapturedAttributeMagnitude(rpgDamageStatics.attackPowerDefinition, evaluationParameters, out var attackPower);
            //parameters.AttemptCalculateCapturedAttributeMagnitude(rpgDamageStatics.healthDefinition, evaluationParameters, out var health);

            var defense = 20 / (20 + defensePower);
            var damageDone = attackPower * defense;
            if (damageDone > 0)
            {
                var evaluatedData = new GameplayModifierEvaluatedData(RPGAttributeSet.GetHealthAttribute(), GameplayModOp.Add, -damageDone);
                outExecutionOutput.AddOutputModifier(in evaluatedData);
            }
        }
    }

    public struct RPGDamageStatics
    {
        public GameplayAttribute attackPower;
        public GameplayEffectAttributeCaptureDefinition attackPowerDefinition;
        
        public GameplayAttribute defensePower;
        public GameplayEffectAttributeCaptureDefinition defensePowerDefinition;

        // public GameplayAttribute health;
        // public GameplayEffectAttributeCaptureDefinition healthDefinition;

        public static RPGDamageStatics Create()
        {
            var rpgDamageStatics = new RPGDamageStatics();
            rpgDamageStatics.attackPower = RPGAttributeSet.GetAttackPowerAttribute();
            rpgDamageStatics.attackPowerDefinition = new GameplayEffectAttributeCaptureDefinition(rpgDamageStatics.attackPower, GameplayEffectAttributeCaptureSource.Source, false);

            rpgDamageStatics.defensePower = RPGAttributeSet.GetDefensePowerAttribute();
            rpgDamageStatics.defensePowerDefinition = new GameplayEffectAttributeCaptureDefinition(rpgDamageStatics.defensePower, GameplayEffectAttributeCaptureSource.Target, false);

            // rpgDamageStatics.health = RPGAttributeSet.GetHealthAttribute();
            // rpgDamageStatics.healthDefinition = new GameplayEffectAttributeCaptureDefinition(rpgDamageStatics.health, GameplayEffectAttributeCaptureSource.Target, false);

            return rpgDamageStatics;
        }
    }
}