using Framework.GameplayTags;
using Framework.Property;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/GameplayEffect", fileName = nameof(GameplayEffect))]
    public class GameplayEffect : ScriptableObject
    {
        [Header("GameplayEffect"), Tooltip("Policy for the duration of this effect")]
        public GameplayEffectDurationType durationPolicy = GameplayEffectDurationType.Instant;
        
        [ShowIf(field = "durationPolicy", value = GameplayEffectDurationType.HasDuration, method = ShowIfAttribute.CompareMethod.Equal)]
        [Tooltip("Duration in seconds. 0.0 for instantaneous effects; -1.0 for infinite duration.")]
        public GameplayEffectModifierMagnitude durationMagnitude;

        [Tooltip("Array of modifiers that will affect the target of this effect")]
        public GameplayModifierInfo[] modifiers;
        
        public GameplayEffectExecutionDefinition[] executions;
        
        [Tooltip("other gameplay effects that will be applied to the target of this effect if this effect applies")]
        public ConditionalGameplayEffect[] conditionalGameplayEffects;
        
        [Header("Period"), Tooltip("Period in seconds. 0.0 for non-periodic effects")]
        public ScalableFloat period;
        
        //[ShowIf(field = "durationPolicy", value = GameplayEffectDurationType.Instant, method = ShowIfAttribute.CompareMethod.Greate)]
        [Tooltip("If true, the effect executes on application and then at every period interval. If false, no execution occurs until the first period elapses.")]
        public bool executePeriodicEffectOnApplication;

        //[ShowIf(field = "durationPolicy", value = GameplayEffectDurationType.Instant, method = ShowIfAttribute.CompareMethod.Greate)]
        public GameplayEffectPeriodInhibitionRemovedPolicy periodicInhibitionPolicy;
        
        [Header("Application"), Tooltip("Probability that this gameplay effect will be applied to the target actor (0.0 for never, 1.0 for always)")]
        public ScalableFloat chanceToApplyToTarget = new ScalableFloat(1);

        public GameplayEffectCustomApplicationRequirement[] applicationRequirements;
        
        [Header("Overflow"), Tooltip("Effects to apply when a stacking effect \"overflows\" its stack count through another attempted application. Added whether the overflow application succeeds or not.")]
        public GameplayEffect[] overflowEffects;

        [Tooltip("If true, stacking attempts made while at the stack count will fail, resulting in the duration and context not being refreshed")]
        public bool denyOverflowApplication;
        
        [ShowIf(field = "denyOverflowApplication", value = true, method = ShowIfAttribute.CompareMethod.Equal)]
        [Tooltip("If true, the entire stack of the effect will be cleared once it overflows")]
        public bool clearStackOnOverflow;
        
        [Header("Expiration"), Tooltip("Effects to apply when this effect is made to expire prematurely (like via a forced removal, clear tags, etc.); Only works for effects with a duration")]
        public GameplayEffect[] prematureExpirationEffectClasses;

        [Tooltip("Effects to apply when this effect expires naturally via its duration; Only works for effects with a duration")]
        public GameplayEffect[] routineExpirationEffectClasses;

        [Header("Display"), Tooltip("If true, cues will only trigger when GE modifiers succeed being applied (whether through modifiers or executions)")]
        public bool requireModifierSuccessToTriggerCues;

        [Tooltip("If true, GameplayCues will only be triggered for the first instance in a stacking GameplayEffect.")]
        public bool suppressStackingCues;

        [Header("Tags"), Tooltip("The GameplayEffect's Tags: tags the the GE *has* and DOES NOT give to the actor.")]
        public GameplayTagContainer gameplayEffectTags;

        [Tooltip("These tags are applied to the actor I am applied to")]
        public GameplayTagContainer ownedTagsContainer;

        [Tooltip("Once Applied, these tags requirements are used to determined if the GameplayEffect is \"on\" or \"off\". A GameplayEffect can be off and do nothing, but still applied.")]
        public GameplayTagRequirements ongoingTagRequirements;

        [Tooltip("Tag requirements for this GameplayEffect to be applied to a target. This is pass/fail at the time of application. If fail, this GE fails to apply.")]
        public GameplayTagRequirements applicationTagRequirements;

        [Tooltip("Tag requirements that if met will remove this effect. Also prevents effect application.")]
        public GameplayTagRequirements removalTagRequirements;

        [Tooltip("GameplayEffects that *have* tags in this container will be cleared upon effect application.")]
        public GameplayTagContainer removeGameplayEffectsWithTags;

        [Tooltip("On Application of an effect, any active effects with this this query that matches against the added effect will be removed. Queries are more powerful but slightly slower than RemoveGameplayEffectsWithTags.")]
        public GameplayEffectQuery removeGameplayEffectQuery;
        
        [Header("Immunity"), Tooltip("Grants the owner immunity from these source tags.")]
        public GameplayTagRequirements grantedApplicationImmunityTags;

        [Tooltip("Grants immunity to GameplayEffects that match this query. Queries are more powerful but slightly slower than GrantedApplicationImmunityTags.")]
        public GameplayEffectQuery grantedApplicationImmunityQuery;


        [Header("Stacking"), Tooltip("How this GameplayEffect stacks with other instances of this same GameplayEffect")]
        public GameplayEffectStackingType stackingType = GameplayEffectStackingType.None;

        [Tooltip("Stack limit for StackingType")]
        public int stackLimitCount;

        [Tooltip("Policy for how the effect duration should be refreshed while stacking")]
        public GameplayEffectStackingDurationPolicy stackDurationRefreshPolicy = GameplayEffectStackingDurationPolicy.RefreshOnSuccessfulApplication;

        [Tooltip("Policy for how the effect period should be reset (or not) while stacking")]
        public GameplayEffectStackingPeriodPolicy stackPeriodResetPolicy = GameplayEffectStackingPeriodPolicy.ResetOnSuccessfulApplication;

        [Tooltip("Policy for how to handle duration expiring on this gameplay effect")]
        public GameplayEffectStackingExpirationPolicy stackExpirationPolicy = GameplayEffectStackingExpirationPolicy.ClearEntireStack;

        [Header("Granted Abilities")]
        public GameplayAbilitySpecDef[] grantedAbilities;
        
        [Header("Display")]
        [Tooltip("Cues to trigger non-simulated reactions in response to this GameplayEffect such as sounds, particle effects, etc")]
        public GameplayEffectCue[] gameplayCues;

        [Tooltip("Data for the UI representation of this effect. This should include things like text, icons, etc. Not available in server-only builds.")]
        public GameplayEffectUIData uiData;
        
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
}