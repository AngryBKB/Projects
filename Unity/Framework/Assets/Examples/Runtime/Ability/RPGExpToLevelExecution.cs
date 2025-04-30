using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/ExecutionCalculations/RPGExpToLevelExecution", fileName = nameof(RPGExpToLevelExecution))]
    public class RPGExpToLevelExecution : GameplayEffectExecutionCalculation
    {
        private static readonly Statics statics;
        private static readonly GameplayEffectCustomExecutionOutput output;

        static RPGExpToLevelExecution()
        {
            statics = Statics.Create();
            output = new GameplayEffectCustomExecutionOutput();
            output.MarkConditionalGameplayEffectsToTrigger();
            output.MarkGameplayCuesHandledManually();
            output.MarkStackCountHandledManually();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            AddAttributeCaptureDefinition(statics.expDefinition);
        }

        public override void Execute(in GameplayEffectCustomExecutionParameters parameters, out GameplayEffectCustomExecutionOutput outExecutionOutput)
        {
            outExecutionOutput = output;
            if (parameters.AttemptCalculateCapturedAttributeMagnitude(in statics.expDefinition, AggregatorEvaluateParameters.empty, out var exp))
            {
                var target = parameters.GetTargetAbilitySystemComponent();
                if (target.GetAbilityOwnerActor() is RPGCharacter character)
                {
                    var level = RPGSystemGlobals.Get().ExpToLevel(exp);
                    if (character.TrySetLevel(level))
                    {
                        target.InvokeGameplayCueEvent(parameters.GetOwningSpec(), GameplayCueEvent.Executed);
                    }
                }
            }
        }

        public struct Statics
        {
            public GameplayEffectAttributeCaptureDefinition expDefinition;

            public static Statics Create()
            {
                var statics = new Statics();
                statics.expDefinition = new GameplayEffectAttributeCaptureDefinition(RPGAttributeSet.GetExpAttribute(), GameplayEffectAttributeCaptureSource.Source, false);
                
                return statics;
            }
        }
    }
}