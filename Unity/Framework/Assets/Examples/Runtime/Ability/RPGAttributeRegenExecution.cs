using System.Collections.Generic;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/ExecutionCalculations/RPGAttributeRegenExecution", fileName = nameof(RPGAttributeRegenExecution))]
    public class RPGAttributeRegenExecution : GameplayEffectExecutionCalculation
    {
        private static readonly Statics statics;
        private static readonly AggregatorEvaluateParameters evaluateParameters = AggregatorEvaluateParameters.empty;

        static RPGAttributeRegenExecution()
        {
            statics = Statics.Create();
        }
        
        public override void GetAttributeCaptureDefinitions(List<GameplayEffectAttributeCaptureDefinition> outCaptureDefinitions)
        {
            base.GetAttributeCaptureDefinitions(outCaptureDefinitions);
            outCaptureDefinitions.Add(statics.healthDefinition);
            outCaptureDefinitions.Add(statics.maxHealthDefinition);
            outCaptureDefinitions.Add(statics.healthRegenDefinition);
            outCaptureDefinitions.Add(statics.manaDefinition);
            outCaptureDefinitions.Add(statics.maxManaDefinition);
            outCaptureDefinitions.Add(statics.manaRegenDefinition);
        }

        public override void Execute(in GameplayEffectCustomExecutionParameters parameters, out GameplayEffectCustomExecutionOutput outExecutionOutput)
        {
            outExecutionOutput = new GameplayEffectCustomExecutionOutput();

            parameters.AttemptCalculateCapturedAttributeMagnitude(statics.healthDefinition, in evaluateParameters, out var health);
            parameters.AttemptCalculateCapturedAttributeMagnitude(statics.maxHealthDefinition, in evaluateParameters, out var maxHealth);
            parameters.AttemptCalculateCapturedAttributeMagnitude(statics.healthRegenDefinition, in evaluateParameters, out var healthRegen);
            parameters.AttemptCalculateCapturedAttributeMagnitude(statics.manaDefinition, in evaluateParameters, out var mana);
            parameters.AttemptCalculateCapturedAttributeMagnitude(statics.maxManaDefinition, in evaluateParameters, out var maxMana);
            parameters.AttemptCalculateCapturedAttributeMagnitude(statics.manaRegenDefinition, in evaluateParameters, out var manaRegen);

            var period = parameters.GetOwningSpec().GetPeriod();
            var healthValue = healthRegen * period;
            healthValue = Mathf.Min(health + healthValue, maxHealth) - health;
            if (healthValue > 0)
            {
                var evaluatedData = new GameplayModifierEvaluatedData(statics.health, GameplayModOp.Add, healthValue);
                outExecutionOutput.AddOutputModifier(in evaluatedData);
            }

            var manaValue = manaRegen * period;
            manaValue = Mathf.Min(mana + manaValue, maxMana) - mana;
            if (manaValue > 0)
            {
                var evaluatedData = new GameplayModifierEvaluatedData(statics.mana, GameplayModOp.Add, manaValue);
                outExecutionOutput.AddOutputModifier(in evaluatedData);
            }
        }

        public struct Statics
        {
            public GameplayAttribute health;
            public GameplayEffectAttributeCaptureDefinition healthDefinition;
            public GameplayEffectAttributeCaptureDefinition maxHealthDefinition;
            public GameplayEffectAttributeCaptureDefinition healthRegenDefinition;

            public GameplayAttribute mana;
            public GameplayEffectAttributeCaptureDefinition manaDefinition;
            public GameplayEffectAttributeCaptureDefinition maxManaDefinition;
            public GameplayEffectAttributeCaptureDefinition manaRegenDefinition;

            public static Statics Create()
            {
                var statics = new Statics();
                statics.health = RPGAttributeSet.GetHealthAttribute();
                statics.healthDefinition = new GameplayEffectAttributeCaptureDefinition(statics.health, GameplayEffectAttributeCaptureSource.Target, false);
                
                var maxHealth = RPGAttributeSet.GetMaxHealthAttribute();
                statics.maxHealthDefinition = new GameplayEffectAttributeCaptureDefinition(maxHealth, GameplayEffectAttributeCaptureSource.Target, false);

                var healthRegen = RPGAttributeSet.GetHealthRegenAttribute();
                statics.healthRegenDefinition = new GameplayEffectAttributeCaptureDefinition(healthRegen, GameplayEffectAttributeCaptureSource.Target, false);

                statics.mana = RPGAttributeSet.GetManaAttribute();
                statics.manaDefinition = new GameplayEffectAttributeCaptureDefinition(statics.mana, GameplayEffectAttributeCaptureSource.Target, false);

                var maxMana = RPGAttributeSet.GetMaxManaAttribute();
                statics.maxManaDefinition = new GameplayEffectAttributeCaptureDefinition(maxMana, GameplayEffectAttributeCaptureSource.Target, false);

                var manaRegen = RPGAttributeSet.GetManaRegenAttribute();
                statics.manaRegenDefinition = new GameplayEffectAttributeCaptureDefinition(manaRegen, GameplayEffectAttributeCaptureSource.Target, false);

                return statics;
            }
        }
    }
}