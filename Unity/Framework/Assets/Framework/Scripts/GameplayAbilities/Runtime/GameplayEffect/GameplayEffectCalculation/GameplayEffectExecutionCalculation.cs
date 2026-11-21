using System.Collections.Generic;
using Framework.GameplayTags;
using Framework.Pool;

namespace Framework.GameplayAbilities
{
    public abstract class GameplayEffectExecutionCalculation : GameplayEffectCalculation
    {
        public abstract void Execute(in GameplayEffectCustomExecutionParameters parameters, out GameplayEffectCustomExecutionOutput outExecutionOutput);
    }

    public readonly struct GameplayEffectCustomExecutionParameters
    {
        private readonly GameplayEffectSpec spec;
        private readonly AbilitySystemComponent targetAbilitySystemComponent;
        private readonly GameplayTagContainer passedInTags;
        private readonly Dictionary<GameplayEffectAttributeCaptureDefinition, Aggregator> scopedModifierAggregators;
        
        public GameplayEffectCustomExecutionParameters(GameplayEffectSpec spec, AbilitySystemComponent targetAbilitySystemComponent, GameplayTagContainer passedInTags, GameplayEffectExecutionScopedModifierInfo[] scopedModifiers)
        {
            this.spec = spec;
            this.targetAbilitySystemComponent = targetAbilitySystemComponent;
            this.passedInTags = passedInTags;
            scopedModifierAggregators = null;

            if (scopedModifiers != null && scopedModifiers.Length > 0)
            {
                scopedModifierAggregators = new Dictionary<GameplayEffectAttributeCaptureDefinition, Aggregator>(GameplayEffectAttributeCaptureDefinition.comparer);
                
                var activeHandle = ActiveGameplayEffectHandle.GenerateNew();
                foreach (var scopedModifier in scopedModifiers)
                {
                    if (!scopedModifierAggregators.TryGetValue(scopedModifier.capturedAttribute, out var scopedAggregator))
                    {
                        var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(scopedModifier.capturedAttribute);
                        if (captureSpec.isValid && captureSpec.AttemptGetAttributeAggregatorSnapshot(out scopedAggregator))
                        {
                            scopedModifierAggregators.Add(scopedModifier.capturedAttribute, scopedAggregator);
                        }
                    }
                    
                    if (scopedAggregator != null && scopedModifier.modifierMagnitude.AttemptCalculateMagnitude(spec, out var modeValue))
                    {
                        scopedAggregator.AddAggregatorMod(modeValue, scopedModifier.modifierOp, scopedModifier.modifierChannel, scopedModifier.sourceTags, scopedModifier.targetTags, activeHandle);
                    }
                    else
                    {
                        if (AbilitySystemLog.IsWarningAllowed())
                        {
                            AbilitySystemLog.Warning("Attempted to apply a scoped modifier from {0}'s {1} magnitude calculation that could not be properly calculated. Some attributes necessary for the calculation were missing.", spec.gameplayEffect.name, scopedModifier.capturedAttribute);
                        }
                    }
                }
            }
        }

        /**
	    * Attempts to calculate the magnitude of a captured attribute given the specified parameters. Can fail if the gameplay spec doesn't have
	    * a valid capture for the attribute.
	    * 
	    * @param InCaptureDef	Attribute definition to attempt to calculate the magnitude of
	    * @param InEvalParams	Parameters to evaluate the attribute under
	    * @param OutMagnitude	[OUT] Computed magnitude
	    * 
	    * @return True if the magnitude was successfully calculated, false if it was not
	    */
        public bool AttemptCalculateCapturedAttributeMagnitude(in GameplayEffectAttributeCaptureDefinition captureDefinition, in AggregatorEvaluateParameters parameters, out float magnitude)
        {
            if (scopedModifierAggregators != null && scopedModifierAggregators.TryGetValue(captureDefinition, out var scopedAggregator))
            {
                magnitude = scopedAggregator.Evaluate(in parameters);
                return true;
            }
            
            var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(in captureDefinition);
            if (captureSpec.isValid)
            {
                return captureSpec.AttemptCalculateAttributeMagnitude(in parameters, out magnitude);
            }

            magnitude = 0;
            return false;
        }

        public bool AttemptCalculateCapturedAttributeMagnitudeWithBase(in GameplayEffectAttributeCaptureDefinition captureDefinition, in AggregatorEvaluateParameters parameters, float baseValue, out float magnitude)
        {
            if (scopedModifierAggregators != null && scopedModifierAggregators.TryGetValue(captureDefinition, out var scopedAggregator))
            {
                magnitude = scopedAggregator.EvaluateWithBase(baseValue, in parameters);
                return true;
            }
            
            var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(in captureDefinition);
            if (captureSpec.isValid)
            {
                return captureSpec.AttemptCalculateAttributeMagnitudeWithBase(in parameters, baseValue, out magnitude);
            }

            magnitude = 0;
            return false;
        }

        public bool AttemptCalculateCapturedAttributeBaseValue(in GameplayEffectAttributeCaptureDefinition captureDefinition, out float magnitude)
        {
            if (scopedModifierAggregators != null && scopedModifierAggregators.TryGetValue(captureDefinition, out var scopedAggregator))
            {
                magnitude = scopedAggregator.GetBaseValue();
                return true;
            }
            
            var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(in captureDefinition);
            if (captureSpec.isValid)
            {
                return captureSpec.AttemptCalculateAttributeBaseValue(out magnitude);
            }

            magnitude = 0;
            return false;
        }

        public bool AttemptCalculateCapturedAttributeBonusMagnitude(in GameplayEffectAttributeCaptureDefinition captureDefinition, in AggregatorEvaluateParameters parameters, out float magnitude)
        {
            if (scopedModifierAggregators != null && scopedModifierAggregators.TryGetValue(captureDefinition, out var scopedAggregator))
            {
                magnitude = scopedAggregator.EvaluateBonus(in parameters);
                return true;
            }
            
            var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(in captureDefinition);
            if (captureSpec.isValid)
            {
                return captureSpec.AttemptCalculateAttributeBonusMagnitude(in parameters, out magnitude);
            }

            magnitude = 0;
            return false;
        }

        /**
         * 返回属性聚合器的一个新快照（叠加 scoped modifier 后的聚合结果）。
         * 无论走 scoped 还是普通捕获路径，返回的都是新建的 Aggregator，所有权归调用方——
         * 用完后必须 ReferencePool.Release(aggregator) 归还，否则池只借不还，每次执行都会新建一批对象。
         */
        public bool AttemptGetCapturedAttributeAggregatorSnapshot(in GameplayEffectAttributeCaptureDefinition captureDefinition, out Aggregator aggregator)
        {
            if (scopedModifierAggregators != null && scopedModifierAggregators.TryGetValue(captureDefinition, out var scopedAggregator))
            {
                aggregator = scopedAggregator.TakeSnapshotOf();
                return true;
            }
            
            var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(in captureDefinition);
            if (captureSpec.isValid)
            {
                return captureSpec.AttemptGetAttributeAggregatorSnapshot(out aggregator);
            }

            aggregator = null;
            return false;
        }
        
        /**
         * 将属性聚合器的快照填充到调用方传入的 aggregator（ref）中。
         * aggregator 的所有权仍在调用方：若其来自 ReferencePool.Get，用完后同样需要 ReferencePool.Release 归还。
         */
        public bool AttemptCapturedAttributeAggregatorSnapshot(in GameplayEffectAttributeCaptureDefinition captureDefinition, ref Aggregator aggregator)
        {
            if (scopedModifierAggregators != null && scopedModifierAggregators.TryGetValue(captureDefinition, out var scopedAggregator))
            {
                scopedAggregator.TakeSnapshotOf(aggregator);
                return true;
            }
            
            var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(in captureDefinition);
            if (captureSpec.isValid)
            {
                return captureSpec.AttemptAttributeAggregatorSnapshot(ref aggregator);
            }

            aggregator = null;
            return false;
        }

        /** 
	    *	Returns all modifiers for a given captured def. Note the returned list is a direct reference to the internal list stored in the attribute aggregators (possibly a snapshot copy or possibly the "real" ones).
	    *	Also note that all modifiers are returned, even ones that do not qualify for the given InEvalParams. You will still need to check ::Qualifies() on the mods themselves to see if they "count".
	    *  (we are returning a direct reference to the internal mod list, so we do not want to remove them or force a copy).
	    *	
	    *	Consider using ForEachQualifiedAttributeMod when you want to "do something for every qualifier mod".
	    */
        public bool AttemptGatherAttributeMods(in GameplayEffectAttributeCaptureDefinition captureDefinition, in AggregatorEvaluateParameters parameters, ref Dictionary<GameplayModifierEvaluationChannel, Dictionary<GameplayModOp, List<AggregatorMod>>> outModMap)
        {
            if (scopedModifierAggregators != null && scopedModifierAggregators.TryGetValue(captureDefinition, out var scopedAggregator))
            {
                scopedAggregator.GetAllAggregatorMods(ref outModMap);
            }
            
            var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(in captureDefinition);
            if (captureSpec.isValid)
            {
                return captureSpec.AttemptGatherAttributeMods(in parameters, ref outModMap);
            }

            return false;
        }

        public bool ForEachQualifiedAttributeMod(in GameplayEffectAttributeCaptureDefinition captureDefinition, in AggregatorEvaluateParameters parameters, AggregatorForEachDelegate action)
        {
            var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(in captureDefinition);
            if (captureSpec.isValid)
            {
                return captureSpec.ForEachQualifiedAttributeMod(in parameters, action);
            }
            
            return false;
        }

        public GameplayEffectSpec GetOwningSpec()
        {
            return spec;
        }

        public AbilitySystemComponent GetSourceAbilitySystemComponent()
        {
            return spec.GetContext().GetInstigatorAbilitySystemComponent();
        }

        public AbilitySystemComponent GetTargetAbilitySystemComponent()
        {
            return targetAbilitySystemComponent;
        }

        public GameplayTagContainer GetPassedInTags()
        {
            return passedInTags;
        }
        
        public void Dispose()
        {
            if (scopedModifierAggregators == null)
            {
                return;
            }

            foreach (var kv in scopedModifierAggregators)
            {
                ReferencePool.Release(kv.Value);
            }
            
            scopedModifierAggregators.Clear();
        }
    }

    public struct GameplayEffectCustomExecutionOutput
    {
        /** Modifiers emitted by the execution */
        private List<GameplayModifierEvaluatedData> outputModifiers;

        /** If true, the execution wants to trigger conditional gameplay effects when it completes */
        private bool triggerConditionalGameplayEffects;

        /** If true, the execution itself has manually handled the stack count of the effect and the GE system doesn't have to automatically handle it */
        private bool handledStackCountManually;

        /** If true, the execution itself has manually invoked all gameplay cues and the GE system doesn't have to automatically handle them. */
        private bool handledGameplayCuesManually;
        
        /** Mark that the execution wants conditional gameplay effects to trigger */
        public void MarkConditionalGameplayEffectsToTrigger()
        {
            triggerConditionalGameplayEffects = true;
        }
        
        /** Simple accessor for determining whether the execution wants conditional gameplay effects to trigger or not */
        public bool ShouldTriggerConditionalGameplayEffects()
        {
            return triggerConditionalGameplayEffects;
        }

        /** Mark that the execution has manually handled the stack count and the GE system should not attempt to automatically act upon it for emitted modifiers */
        public void MarkStackCountHandledManually()
        {
            handledStackCountManually = true;
        }

        /** Simple accessor for determining whether the execution has manually handled the stack count or not */
        public bool IsStackCountHandledManually()
        {
            return handledStackCountManually;
        }

        /** Accessor for determining if GameplayCue events have already been handled */
        public bool AreGameplayCuesHandledManually()
        {
            return handledGameplayCuesManually;
        }

        /** Mark that the execution wants conditional gameplay effects to trigger */
        public void MarkGameplayCuesHandledManually()
        {
            handledGameplayCuesManually = true;
        }

        public bool HasOutputModifiers()
        {
            return outputModifiers != null && outputModifiers.Count > 0;
        }

        /** Add the specified evaluated data to the execution's output modifiers */
        public void AddOutputModifier(in GameplayModifierEvaluatedData mod)
        {
            if (outputModifiers == null)
            {
                outputModifiers = ListPool.Get<GameplayModifierEvaluatedData>();
            }

            outputModifiers.Add(mod);
        }

        /** Simple accessor to output modifiers of the execution */
        public List<GameplayModifierEvaluatedData> GetOutputModifiers()
        {
            return outputModifiers;
        }

        /** Simple accessor to output modifiers of the execution */
        void GetOutputModifiers(List<GameplayModifierEvaluatedData> outOutputModifiers)
        {
            if (outputModifiers == null || outOutputModifiers == null)
            {
                return;
            }

            outOutputModifiers.AddRange(outputModifiers);
        }

        public void Dispose()
        {
            if (outputModifiers != null)
            {
                ListPool.Release(outputModifiers);
                outputModifiers = null;
            }
        }
    }
}