using System;
using System.Runtime.CompilerServices;
using Framework.Gameplay;
using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    [Serializable]
    public struct ScalableFloat
    {
        public float value;
        public CurveTableHandel curveTable;

        public ScalableFloat(float value)
        {
            this.value = value;
            curveTable = new CurveTableHandel();
        }

        public readonly float GetValueAtLevel(int level)
        {
            if (curveTable.isValid)
            {
                return value * curveTable.GetValueAtLevel(level);
            }

            return value;
        }
        
        public readonly float GetValueAtLevel(float level)
        {
            if (curveTable.isValid)
            {
                return value * curveTable.GetValueAtLevel(level);
            }

            return value;
        }
    }
    
    [Serializable]
    public struct SetByCallerFloat
    {
        public GameplayTag tag;
    }

    [Serializable]
    public struct AttributeBasedFloat
    {
        /** Attribute backing the calculation */
        public GameplayEffectAttributeCaptureDefinition backingAttribute;
        
        /** Calculation policy in regards to the attribute */
        public AttributeBasedFloatCalculationType attributeCalculationType;

        /** Channel to terminate evaluation on when using AttributeEvaluatedUpToChannel calculation type */
        public GameplayModifierEvaluationChannel finalChannel;
        
        /** Coefficient to the attribute calculation */
        public ScalableFloat coefficient;

        /** Additive value to the attribute calculation, added in before the coefficient applies */
        public ScalableFloat preMultiplyAdditiveValue;

        /** Additive value to the attribute calculation, added in after the coefficient applies */
        public ScalableFloat postMultiplyAdditiveValue;
        
        /** Filter to use on source tags; If specified, only modifiers applied with all of these tags will factor into the calculation */
        public GameplayTagContainer sourceTagFilter;

        /** Filter to use on target tags; If specified, only modifiers applied with all of these tags will factor into the calculation */
        public GameplayTagContainer targetTagFilter;
        
        public float CalculateMagnitude(GameplayEffectSpec spec)
        {
            var captureSpec = spec.capturedRelevantAttributes.FindCaptureSpecByDefinition(backingAttribute);
            if (!captureSpec.isValid)
            {
                if (AbilitySystemLog.IsErrorAllowed())
                {
                    AbilitySystemLog.Error("Attempted to calculate an attribute-based float from spec: {0} that did not have the required captured attribute: {1}", spec.gameplayEffect.name, backingAttribute.ToString());
                }
                
                return 0;
            }

            float value;
            if (attributeCalculationType == AttributeBasedFloatCalculationType.AttributeBaseValue)
            {
                captureSpec.AttemptCalculateAttributeBaseValue(out value);
            }
            else
            {
                var evaluationParameters = new AggregatorEvaluateParameters(spec.capturedSourceTags.GetAggregatedTags(), spec.capturedTargetTags.GetAggregatedTags(), sourceTagFilter, targetTagFilter);

                if (attributeCalculationType == AttributeBasedFloatCalculationType.AttributeMagnitude)
                {
                    captureSpec.AttemptCalculateAttributeMagnitude(in evaluationParameters, out value);
                }
                else if (attributeCalculationType == AttributeBasedFloatCalculationType.AttributeBonusMagnitude)
                {
                    captureSpec.AttemptCalculateAttributeBonusMagnitude(in evaluationParameters, out value);
                }
                else if (attributeCalculationType == AttributeBasedFloatCalculationType.AttributeMagnitudeEvaluatedUpToChannel)
                {
                    var channel = finalChannel;
                    if (!AbilitySystemGlobals.Get().ShouldAllowGameplayModEvaluationChannels())
                    {
                        channel = GameplayModifierEvaluationChannel.Channel0;
                    }
                    
                    captureSpec.AttemptCalculateAttributeMagnitudeUpToChannel(in evaluationParameters, channel, out value);
                }
                else
                {
                    value = 0;
                }
            }

            var level = spec.GetLevel();
            return coefficient.GetValueAtLevel(level) * (value + preMultiplyAdditiveValue.GetValueAtLevel(level)) + postMultiplyAdditiveValue.GetValueAtLevel(level);
        }
    }
    
    public enum AttributeBasedFloatCalculationType
    {
        /** Use the final evaluated magnitude of the attribute. */
        AttributeMagnitude,
        /** Use the base value of the attribute. */
        AttributeBaseValue,
        /** Use the "bonus" evaluated magnitude of the attribute: Equivalent to (FinalMag - BaseValue). */
        AttributeBonusMagnitude,
        /** Use a calculated magnitude stopping with the evaluation of the specified "Final Channel" */
        AttributeMagnitudeEvaluatedUpToChannel
    };

    [Serializable]
    public struct CustomCalculationBasedFloat
    {
        public GameplayModMagnitudeCalculation calculationClassMagnitude;
        
        /** Coefficient to the attribute calculation */
        public ScalableFloat coefficient;

        /** Additive value to the attribute calculation, added in before the coefficient applies */
        public ScalableFloat preMultiplyAdditiveValue;

        /** Additive value to the attribute calculation, added in after the coefficient applies */
        public ScalableFloat postMultiplyAdditiveValue;

        public float CalculateMagnitude(GameplayEffectSpec spec)
        {
            float value;
            if (calculationClassMagnitude != null)
            {
                value = calculationClassMagnitude.CalculateBaseMagnitude(spec);
            }
            else
            {
                value = 0;
            }

            var level = spec.GetLevel();
            return coefficient.GetValueAtLevel(level) * (value + preMultiplyAdditiveValue.GetValueAtLevel(level)) + postMultiplyAdditiveValue.GetValueAtLevel(level);
        }
    }
    
    public readonly struct GameplayEventData
    {
        public readonly GameplayTag eventTag;
        public readonly Actor instigator;
        public readonly Actor target;

        public readonly GameplayTagContainer instigatorTags;
        public readonly GameplayTagContainer targetTags;

        public readonly float eventMagnitude;

        public readonly IGameplayCustomData optionalObject;

        private static readonly GameplayEventData emptyData = new GameplayEventData();

        public static GameplayEventData empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyData;
            }
        }
        
        public GameplayEventData(GameplayTag eventTag, Actor instigator, Actor target, float eventMagnitude = 0, IGameplayCustomData optionalObject = null) : this(eventTag, instigator, target, GameplayTagContainer.Empty, GameplayTagContainer.Empty, eventMagnitude, optionalObject)
        {

        }

        public GameplayEventData(GameplayTag eventTag, GameplayEventData other) : this(eventTag, other.instigator, other.target, other.instigatorTags, other.targetTags, other.eventMagnitude, other.optionalObject)
        {
            
        }

        public GameplayEventData(GameplayTag eventTag, Actor instigator, Actor target, GameplayTagContainer instigatorTags, GameplayTagContainer targetTags, float eventMagnitude = 0, IGameplayCustomData optionalObject = null)
        {
            this.eventTag = eventTag;
            this.instigator = instigator;
            this.target = target;
            this.instigatorTags = instigatorTags;
            this.targetTags = targetTags;
            this.eventMagnitude = eventMagnitude;
            this.optionalObject = optionalObject;
        }
    }
    
    public struct ActiveGameplayEffectEvents
    {
        public event ActiveGameplayEffectRemovedWithInfoDelegate onEffectRemovedEvent;
        public event ActiveGameplayEffectStackCountChangedDelegate onStackCountChangedEvent;
        public event ActiveGameplayEffectTimeChangedDelegate onTimeChangedEvent;
        public event ActiveGameplayEffectInhibitionChangedDelegate onInhibitionChangedEvent;
        
        public void OnEffectRemoved(in GameplayEffectRemovalInfo removalInfo)
        {
            if (onEffectRemovedEvent != null)
            {
                onEffectRemovedEvent.Invoke(in removalInfo);
            }
        }
        
        public void OnStackCountChanged(ActiveGameplayEffect activeEffect, int newCount, int previousCount)
        {
            if (onStackCountChangedEvent != null)
            {
                onStackCountChangedEvent.Invoke(activeEffect, newCount, previousCount);
            }
        }

        public void OnTimeChanged(ActiveGameplayEffect activeEffect, float duration, float leftDuration)
        {
            if (onTimeChangedEvent != null)
            {
                onTimeChangedEvent.Invoke(activeEffect, duration, leftDuration);
            }
        }
        
        public void OnInhibitionChanged(ActiveGameplayEffect activeEffect, bool isInhibited)
        {
            if (onInhibitionChangedEvent != null)
            {
                onInhibitionChangedEvent.Invoke(activeEffect, isInhibited);
            }
        }

        public void Clear()
        {
            onEffectRemovedEvent = null;
            onStackCountChangedEvent = null;
            onTimeChangedEvent = null;
            onInhibitionChangedEvent = null;
        }
    };

    public readonly struct GameplayEffectModCallbackData
    {
        public readonly GameplayEffectSpec spec;
        public readonly GameplayModifierEvaluatedData evaluatedData;
        public readonly AbilitySystemComponent target;

        public GameplayEffectModCallbackData(GameplayEffectSpec spec, in GameplayModifierEvaluatedData evaluatedData, AbilitySystemComponent target)
        {
            this.spec = spec;
            this.evaluatedData = evaluatedData;
            this.target = target;
        }
    }

    public struct GameplayModifierEvaluatedData
    {
        public readonly GameplayAttribute attribute;
        public readonly GameplayModOp modOp;
        public float magnitude;
        public readonly ActiveGameplayEffectHandle handle;
        
        public GameplayModifierEvaluatedData(GameplayAttribute attribute, GameplayModOp modOp, float magnitude)
        {
            this.attribute = attribute;
            this.modOp = modOp;
            this.magnitude = magnitude;
            handle = ActiveGameplayEffectHandle.empty;
        }

        public GameplayModifierEvaluatedData(GameplayAttribute attribute, GameplayModOp modOp, float magnitude, ActiveGameplayEffectHandle handle)
        {
            this.attribute = attribute;
            this.modOp = modOp;
            this.magnitude = magnitude;
            this.handle = handle;
        }
    }
}