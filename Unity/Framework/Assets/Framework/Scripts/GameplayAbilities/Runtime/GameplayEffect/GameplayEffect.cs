using System;
using Framework.GameplayTags;
using Framework.Property;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/GameplayEffect", fileName = nameof(GameplayEffect))]
    public class GameplayEffect : ScriptableObject
    {
        public GameplayEffectDurationType durationPolicy = GameplayEffectDurationType.Instant;
        public GameplayEffectModifierMagnitude durationMagnitude = new GameplayEffectModifierMagnitude(GameplayEffectMagnitudeCalculation.ScalableFloat);
        public ScalableFloat period;
        public bool executePeriodicEffectOnApplication;
        public GameplayEffectPeriodInhibitionRemovedPolicy periodicInhibitionPolicy;
        public ScalableFloat chanceToApplyToTarget = new ScalableFloat() { value = 1, curve = new AnimationCurve() };

        public GameplayEffectCustomApplicationRequirement[] applicationRequirements;
        
        /** Array of modifiers that will affect the target of this effect */
        public GameplayModifierInfo[] modifiers;

        /** The GameplayEffect's Tags: tags the the GE *has* and DOES NOT give to the actor. */
        public GameplayTagContainer gameplayEffectTags;
        
        /** "These tags are applied to the actor I am applied to" */
        public GameplayTagContainer ownedTagsContainer;
        
        /** Once Applied, these tags requirements are used to determined if the GameplayEffect is "on" or "off". A GameplayEffect can be off and do nothing, but still applied. */
        public GameplayTagRequirements ongoingTagRequirements;

        /** Tag requirements for this GameplayEffect to be applied to a target. This is pass/fail at the time of application. If fail, this GE fails to apply. */
        public GameplayTagRequirements applicationTagRequirements;

        /** Tag requirements that if met will remove this effect. Also prevents effect application. */
        public GameplayTagRequirements removalTagRequirements;

        /** GameplayEffects that *have* tags in this container will be cleared upon effect application. */
        public GameplayTagContainer removeGameplayEffectsWithTags;

        /** Grants the owner immunity from these source tags.  */
        public GameplayTagRequirements grantedApplicationImmunityTags;

        /** Grants immunity to GameplayEffects that match this query. Queries are more powerful but slightly slower than GrantedApplicationImmunityTags. */
        public GameplayEffectQuery grantedApplicationImmunityQuery;

        public GameplayEffectQuery removeGameplayEffectQuery;

        /** How this GameplayEffect stacks with other instances of this same GameplayEffect */
        public GameplayEffectStackingType stackingType = GameplayEffectStackingType.None;

        /** Stack limit for StackingType */
        public int stackLimitCount;

        /** Policy for how the effect duration should be refreshed while stacking */
        public GameplayEffectStackingDurationPolicy stackDurationRefreshPolicy = GameplayEffectStackingDurationPolicy.RefreshOnSuccessfulApplication;

        /** Policy for how the effect period should be reset (or not) while stacking */
        public GameplayEffectStackingPeriodPolicy stackPeriodResetPolicy = GameplayEffectStackingPeriodPolicy.ResetOnSuccessfulApplication;

        /** Policy for how to handle duration expiring on this gameplay effect */
        public GameplayEffectStackingExpirationPolicy stackExpirationPolicy = GameplayEffectStackingExpirationPolicy.ClearEntireStack;

        /** If true, GameplayCues will only be triggered for the first instance in a stacking GameplayEffect. */
        public bool suppressStackingCues;
        
        public bool hasGrantedApplicationImmunityQuery { get; private set; }
        public bool hasRemoveGameplayEffectsQuery { get; private set; }

        public const float INFINITE_DURATION = -1;
        public const float INSTANT_APPLICATION = 0;
        public const float NO_PERIOD = 0;
        public const float INVALID_LEVEL = -1;

        private void OnEnable()
        {
            hasRemoveGameplayEffectsQuery = !removeGameplayEffectQuery.IsEmpty();
            hasGrantedApplicationImmunityQuery = !grantedApplicationImmunityQuery.IsEmpty();
        }
    }

    public enum GameplayEffectDurationType
    {
        /** This effect applies instantly */
        Instant,

        /** This effect lasts forever */
        Infinite,
        /** The duration of this effect will be specified by a magnitude */
        HasDuration
    };
    
    public enum GameplayEffectPeriodInhibitionRemovedPolicy
    {
        /** Does not reset. The period timing will continue as if the inhibition hadn't occurred. */
        NeverReset,

        /** Resets the period. The next execution will occur one full period from when inhibition is removed. */
        ResetPeriod,

        /** Executes immediately and resets the period. */
        ExecuteAndResetPeriod,
    };

    public enum GameplayEffectMagnitudeCalculation
    {
        /** Use a simple, scalable float for the calculation. */
        ScalableFloat,
        /** Perform a calculation based upon an attribute. */
        AttributeBased,
        /** Perform a custom calculation, capable of capturing and acting on multiple attributes, in either BP or native. */
        CustomCalculationClass,	
        /** This magnitude will be set explicitly by the code/blueprint that creates the spec. */
        SetByCaller,
    };
    
    public enum GameplayEffectStackingType
    {
        /** No stacking. Multiple applications of this GameplayEffect are treated as separate instances. */
        None,
        /** Each caster has its own stack. */
        AggregateBySource,
        /** Each target has its own stack. */
        AggregateByTarget,
    };
    
    public enum GameplayEffectStackingDurationPolicy
    {
        /** The duration of the effect will be refreshed from any successful stack application */
        RefreshOnSuccessfulApplication,

        /** The duration of the effect will never be refreshed */
        NeverRefresh,
    };

    public enum GameplayEffectStackingPeriodPolicy
    {
        /** Any progress toward the next tick of a periodic effect is discarded upon any successful stack application */
        ResetOnSuccessfulApplication,

        /** The progress toward the next tick of a periodic effect will never be reset, regardless of stack applications */
        NeverReset,
    };
    
    public enum GameplayEffectStackingExpirationPolicy
    {
        /** The entire stack is cleared when the active gameplay effect expires  */
        ClearEntireStack,

        /** The current stack count will be decremented by 1 and the duration refreshed. The GE is not "reapplied", just continues to exist with one less stacks. */
        RemoveSingleStackAndRefreshDuration,

        /** The duration of the gameplay effect is refreshed. This essentially makes the effect infinite in duration. This can be used to manually handle stack decrements via OnStackCountChange callback */
        RefreshDuration,
    };
    
    [Serializable]
    public struct GameplayEffectModifierMagnitude
    {
        [SerializeField]
        private GameplayEffectMagnitudeCalculation magnitudeCalculationType;
        
        //[ShowIf(field = "magnitudeCalculationType", method = ShowIfAttribute.CompareMethod.Equal, value = GameplayEffectMagnitudeCalculation.ScalableFloat)]
        [SerializeField]
        private ScalableFloat scalableFloatMagnitude;

        //[ShowIf(field = "magnitudeCalculationType", method = ShowIfAttribute.CompareMethod.Equal, value = GameplayEffectMagnitudeCalculation.SetByCaller)]
        [SerializeField]
        private SetByCallerFloat setByCallerMagnitude;

        public GameplayEffectModifierMagnitude(GameplayEffectMagnitudeCalculation magnitudeCalculationType)
        {
            this.magnitudeCalculationType = magnitudeCalculationType;
            scalableFloatMagnitude = new ScalableFloat();
            setByCallerMagnitude = new SetByCallerFloat();
        }

        public bool AttemptCalculateMagnitude(GameplayEffectSpec spec, out float calculatedMagnitude, bool warnIfSetByCallerFail = true, float defaultSetbyCaller = 0)
        {
            var canCalc = CanCalculateMagnitude(spec);
            switch (magnitudeCalculationType)
            {
                case GameplayEffectMagnitudeCalculation.ScalableFloat:
                    calculatedMagnitude = scalableFloatMagnitude.GetValueAtLevel(spec.level);
                    break;
                case GameplayEffectMagnitudeCalculation.AttributeBased:
                    calculatedMagnitude = 0;
                    break;
                case GameplayEffectMagnitudeCalculation.CustomCalculationClass:
                    calculatedMagnitude = 0;
                    break;
                case GameplayEffectMagnitudeCalculation.SetByCaller:
                    calculatedMagnitude = spec.GetSetByCallerTagMagnitude(setByCallerMagnitude.tag, warnIfSetByCallerFail, defaultSetbyCaller);
                    break;
                default:
                    calculatedMagnitude = 0;
                    break;
            }

            return canCalc;
        }

        public bool CanCalculateMagnitude(GameplayEffectSpec spec)
        {
            return true;
        }

        public GameplayEffectMagnitudeCalculation GetMagnitudeCalculationType()
        {
            return magnitudeCalculationType;
        }
    }

    [Serializable]
    public struct GameplayTagRequirements
    {
        /** All of these tags must be present */
        public GameplayTagContainer requireTags;

        /** None of these tags may be present */
        public GameplayTagContainer ignoreTags;

        /** True if all required tags and no ignore tags found */
        public bool RequirementsMet(GameplayTagContainer container)
        {
            var hasRequireTags = container.HasAll(requireTags);
            var hasIgnoreTags = container.HasAny(ignoreTags);
            return hasRequireTags && !hasIgnoreTags;
        }

        /** True if neither RequireTags or IgnoreTags has any tags */
        public bool IsEmpty()
        {
            return requireTags.IsEmpty && ignoreTags.IsEmpty;
        }
    }

    public enum GameplayModOp
    {
        /** Defines the ways that mods will modify attributes. Numeric ones operate on the existing value, override ignores it */
        /** Numeric. */
        Add = 0,

        /** Numeric. */
        Multiply,

        /** Numeric. */
        Divide,

        /** Other. */
        Override, // This should always be the first non numeric ModOp

        // This must always be at the end.
        Max
    }
    
    [Serializable]
    public struct GameplayModifierInfo
    {
        /** The Attribute we modify or the GE we modify modifies. */
        public GameplayAttribute attribute;

        /** The numeric operation of this modifier: Override, Add, Multiply, etc  */
        public GameplayModOp modifierOp;

        /** Magnitude of the modifier */
        public GameplayEffectModifierMagnitude modifierMagnitude;

        public GameplayTagRequirements sourceTags;

        public GameplayTagRequirements targetTags;
    }
}