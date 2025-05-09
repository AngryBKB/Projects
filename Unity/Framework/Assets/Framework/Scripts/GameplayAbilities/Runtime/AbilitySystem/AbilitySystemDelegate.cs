using System.Runtime.CompilerServices;
using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public delegate void GameplayAbilityGenericDelegate(GameplayAbilitySpecHandle handle, GameplayAbility ability);

    public delegate void GameplayAbilityFailedDelegate(GameplayAbility ability, GameplayTagContainer failureReason);

    public delegate void GameplayAbilityEndedWithDataDelegate(in AbilityEndedData data);

    public delegate void GameplayEffectTagCountChangedDelegate(GameplayTag tag, int count);

    public delegate void GameplayEventDelegate(in GameplayEventData data);

    public delegate void GameplayEventTagDelegate(in GameplayEventData data);

    public delegate void GameplayEffectImmunityBlockDelegate(GameplayEffectSpec spec, ActiveGameplayEffect immunityEffect);

    public delegate void ActiveGameplayEffectRemovedWithInfoDelegate(in GameplayEffectRemovalInfo info);

    public delegate void ActiveGameplayEffectStackCountChangedDelegate(ActiveGameplayEffect activeEffect, int newCount, int previousCount);

    public delegate void ActiveGameplayEffectTimeChangedDelegate(ActiveGameplayEffect activeEffect, float duration, float leftDuration);

    public delegate void ActiveGameplayEffectInhibitionChangedDelegate(ActiveGameplayEffect activeEffect, bool isInhibited);
    
    public delegate void ActiveGameplayEffectAddedOrRemovedDelegate(ActiveGameplayEffect activeEffect);

    public delegate void GameplayEffectAppliedDelegate(AbilitySystemComponent abilitySystemComponent, GameplayEffectSpec spec, ActiveGameplayEffectHandle handle);

    public delegate void GameplayAttributeValueChangedDelegate(in GameplayAttributeValueChangedData data);

    public delegate void AnyGameplayAttributeValueChangedDelegate(in GameplayAttribute attribute, in GameplayAttributeValueChangedData data);

    public delegate void AggregatorCustomQualifiesFunc(Aggregator aggregator);

    public delegate void AggregatorDirty(Aggregator aggregator, in GameplayAttribute attribute, bool fromRecursiveCall);

    public delegate bool ActiveGameplayEffectQueryCustomMatchDelegate(GameplayEffectSpec spec);
    
    public struct AbilityEndedData
    {
        public GameplayAbility ability;
        public GameplayAbilitySpecHandle handle;
        public bool wasCancelled;
    }

    public readonly struct GameplayEffectRemovalInfo
    {
        /** True when the gameplay effect's duration has not expired, meaning the gameplay effect is being forcefully removed.  */
        public readonly bool prematureRemoval;

        /** Number of Stacks this gameplay effect had before it was removed. */
        public readonly int stackCount;

        /** Actor this gameplay effect was targeting. */
        public readonly GameplayEffectContextHandle context;

        public GameplayEffectRemovalInfo(bool prematureRemoval, int stackCount, GameplayEffectContextHandle context)
        {
            this.prematureRemoval = prematureRemoval;
            this.stackCount = stackCount;
            this.context = context;
        }
    }

    public struct ActiveGameplayEffectTimeInfo
    {
        public ActiveGameplayEffectHandle handle;
        public float duration;
        public float durationRemaining;
        public float period;
        public float periodRemaining;

        private static readonly ActiveGameplayEffectTimeInfo emptyInfo = new ActiveGameplayEffectTimeInfo();

        public static ActiveGameplayEffectTimeInfo empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyInfo;
            }
        }

        public bool isValid
        {
            get
            {
                return handle != ActiveGameplayEffectHandle.empty;
            }
        }

        public void ReduceDurationRemaining(float time)
        {
            durationRemaining -= time;
            if (durationRemaining < 0)
            {
                durationRemaining = 0;
            }
        }

        public ActiveGameplayEffectTimeInfo(ActiveGameplayEffectHandle handle, float duration, float durationRemaining, float period, float periodRemaining)
        {
            this.handle = handle;
            this.duration = duration;
            this.durationRemaining = durationRemaining;
            this.period = period;
            this.periodRemaining = periodRemaining;
        }
    }

    public readonly struct GameplayAttributeValueChangedData
    {
        public readonly GameplayAttribute attribute;
        public readonly float newValue;
        public readonly float oldValue;
        public readonly GameplayEffectModCallbackData? modData;

        public GameplayAttributeValueChangedData(GameplayAttribute attribute, float newValue, float oldValue, GameplayEffectModCallbackData? modData)
        {
            this.attribute = attribute;
            this.newValue = newValue;
            this.oldValue = oldValue;
            this.modData = modData;
        }
    }
}