using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/ExecutionCalculations/RPGAttributeRegenExecution", fileName = nameof(RPGAttributeRegenExecution))]
    public class RPGAttributeRegenExecution : GameplayEffectExecutionCalculation
    {
        private static readonly RPGAttributeRegenStatics rpgAttributeRegenStatics;
        private static readonly AggregatorEvaluateParameters evaluateParameters = new AggregatorEvaluateParameters();

        static RPGAttributeRegenExecution()
        {
            rpgAttributeRegenStatics = RPGAttributeRegenStatics.Create();
        }
        
        protected override void OnEnable()
        {
            base.OnEnable();
            AddAttributeCaptureDefinition(rpgAttributeRegenStatics.healthDefinition);
            AddAttributeCaptureDefinition(rpgAttributeRegenStatics.maxHealthDefinition);
            AddAttributeCaptureDefinition(rpgAttributeRegenStatics.healthRegenDefinition);
            AddAttributeCaptureDefinition(rpgAttributeRegenStatics.manaDefinition);
            AddAttributeCaptureDefinition(rpgAttributeRegenStatics.maxManaDefinition);
            AddAttributeCaptureDefinition(rpgAttributeRegenStatics.manaRegenDefinition);
        }
        
        public override void Execute(in GameplayEffectCustomExecutionParameters parameters, out GameplayEffectCustomExecutionOutput outExecutionOutput)
        {
            outExecutionOutput = new GameplayEffectCustomExecutionOutput();

            parameters.AttemptCalculateCapturedAttributeMagnitude(rpgAttributeRegenStatics.healthDefinition, in evaluateParameters, out var health);
            parameters.AttemptCalculateCapturedAttributeMagnitude(rpgAttributeRegenStatics.maxHealthDefinition, in evaluateParameters, out var maxHealth);
            parameters.AttemptCalculateCapturedAttributeMagnitude(rpgAttributeRegenStatics.healthRegenDefinition, in evaluateParameters, out var healthRegen);
            parameters.AttemptCalculateCapturedAttributeMagnitude(rpgAttributeRegenStatics.manaDefinition, in evaluateParameters, out var mana);
            parameters.AttemptCalculateCapturedAttributeMagnitude(rpgAttributeRegenStatics.maxManaDefinition, in evaluateParameters, out var maxMana);
            parameters.AttemptCalculateCapturedAttributeMagnitude(rpgAttributeRegenStatics.manaRegenDefinition, in evaluateParameters, out var manaRegen);

            var period = parameters.GetOwningSpec().GetPeriod();
            var healhValue = healthRegen * period;
            healhValue = Mathf.Min(health + healhValue, maxHealth) - health;
            if (healhValue > 0)
            {
                var evaluatedData = new GameplayModifierEvaluatedData(rpgAttributeRegenStatics.health, GameplayModOp.Add, healhValue);
                outExecutionOutput.AddOutputModifier(in evaluatedData);
            }

            var manaValue = manaRegen * period;
            manaValue = Mathf.Min(mana + manaValue, maxMana) - mana;
            if (manaValue > 0)
            {
                var evaluatedData = new GameplayModifierEvaluatedData(rpgAttributeRegenStatics.mana, GameplayModOp.Add, manaValue);
                outExecutionOutput.AddOutputModifier(in evaluatedData);
            }
        }
    }
    
    public struct RPGAttributeRegenStatics
    {
        public GameplayAttribute health;
        public GameplayEffectAttributeCaptureDefinition healthDefinition;
        
        public GameplayAttribute maxHealth;
        public GameplayEffectAttributeCaptureDefinition maxHealthDefinition;
        
        public GameplayAttribute healthRegen;
        public GameplayEffectAttributeCaptureDefinition healthRegenDefinition;
        
        public GameplayAttribute mana;
        public GameplayEffectAttributeCaptureDefinition manaDefinition;
        
        public GameplayAttribute maxMana;
        public GameplayEffectAttributeCaptureDefinition maxManaDefinition;
        
        public GameplayAttribute manaRegen;
        public GameplayEffectAttributeCaptureDefinition manaRegenDefinition;

        public static RPGAttributeRegenStatics Create()
        {
            var rpgAttributeRegenStatics = new RPGAttributeRegenStatics();
            rpgAttributeRegenStatics.health = RPGAttributeSet.GetHealthAttribute();
            rpgAttributeRegenStatics.healthDefinition = new GameplayEffectAttributeCaptureDefinition(rpgAttributeRegenStatics.health, GameplayEffectAttributeCaptureSource.Target, false);
            rpgAttributeRegenStatics.maxHealth = RPGAttributeSet.GetMaxHealthAttribute();
            rpgAttributeRegenStatics.maxHealthDefinition = new GameplayEffectAttributeCaptureDefinition(rpgAttributeRegenStatics.maxHealth, GameplayEffectAttributeCaptureSource.Target, false);

            rpgAttributeRegenStatics.healthRegen = RPGAttributeSet.GetHealthRegenAttribute();
            rpgAttributeRegenStatics.healthRegenDefinition = new GameplayEffectAttributeCaptureDefinition(rpgAttributeRegenStatics.healthRegen, GameplayEffectAttributeCaptureSource.Target, false);

            rpgAttributeRegenStatics.mana = RPGAttributeSet.GetManaAttribute();
            rpgAttributeRegenStatics.manaDefinition = new GameplayEffectAttributeCaptureDefinition(rpgAttributeRegenStatics.mana, GameplayEffectAttributeCaptureSource.Target, false);

            rpgAttributeRegenStatics.maxMana = RPGAttributeSet.GetMaxManaAttribute();
            rpgAttributeRegenStatics.maxManaDefinition = new GameplayEffectAttributeCaptureDefinition(rpgAttributeRegenStatics.maxMana, GameplayEffectAttributeCaptureSource.Target, false);

            rpgAttributeRegenStatics.manaRegen = RPGAttributeSet.GetManaRegenAttribute();
            rpgAttributeRegenStatics.manaRegenDefinition = new GameplayEffectAttributeCaptureDefinition(rpgAttributeRegenStatics.manaRegen, GameplayEffectAttributeCaptureSource.Target, false);

            return rpgAttributeRegenStatics;
        }
    }
}