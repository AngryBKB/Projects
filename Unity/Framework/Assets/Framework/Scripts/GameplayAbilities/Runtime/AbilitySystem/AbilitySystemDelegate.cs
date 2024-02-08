using System.Runtime.CompilerServices;
using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public delegate void GameplayAbilityGenericDelegate(GameplayAbility ability);

    public delegate void GameplayAbilityFailedDelegate(GameplayAbility ability, GameplayTagContainer failureReason);

    public delegate void GameplayAbilityEndedWithDataDelegate(AbilityEndedData data);

    public delegate void GameplayEffectTagCountChangeDelegate(GameplayTag tag, int count);

    public delegate void GameplayEventDelegate(GameplayEventData data);

    public delegate void GameplayEventTagDelegate(GameplayTag tag, GameplayEventData data);

    public delegate void GameplayEffectImmunityBlockDelegate(GameplayEffectSpec spec, ActiveGameplayEffect immunityEffect);

    public delegate void ActiveGameplayEffectRemovedWithInfoDelegate(GameplayEffectRemovalInfo info);

    public delegate void ActiveGameplayEffectStackChangedDelegate(ActiveGameplayEffect activeEffect, int newCount, int previousCount);

    public delegate void ActiveGameplayEffectTimeChangedDelegate(ActiveGameplayEffect activeEffect, float duration, float leftDuration);

    public delegate void ActiveGameplayEffectInhibitionChangedDelegate(ActiveGameplayEffect activeEffect, bool isInhibited);
    
    public delegate void ActiveGameplayEffectAddedOrRemovedDelegate(ActiveGameplayEffect activeEffect);
    
    
    public struct AbilityEndedData
    {
        public GameplayAbility ability;
        public GameplayAbilitySpecHandle handle;
        public bool wasCancelled;
    }

    public struct GameplayEffectRemovalInfo
    {
        /** True when the gameplay effect's duration has not expired, meaning the gameplay effect is being forcefully removed.  */
        public bool prematureRemoval;

        /** Number of Stacks this gameplay effect had before it was removed. */
        public int stackCount;

        /** Actor this gameplay effect was targeting. */
        public GameplayEffectContextHandle context;
    }

    public struct ActiveGameplayEffectTimeInfo
    {
        public ActiveGameplayEffectHandle handle;
        public float duration;
        public float leftDuration;
        public float period;
        public float leftPeriod;

        private static ActiveGameplayEffectTimeInfo emptyInfo = new ActiveGameplayEffectTimeInfo();

        public static ActiveGameplayEffectTimeInfo empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyInfo;
            }
        }
    }
}