using System.Runtime.CompilerServices;
using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/AbilitySystemGlobals", fileName = nameof(AbilitySystemGlobals))]
    public class AbilitySystemGlobals : ScriptableObject
    {
        [SerializeField]
        private GameplayCueManager gameplayCueManager;
        
        [SerializeField]
        private GameplayTag activateFailTagsBlockedTag;
        
        [SerializeField]
        private GameplayTag activateFailTagsMissingTag;
        
        [SerializeField]
        private GameplayTag activateFailCooldownTag;
        
        [SerializeField]
        private GameplayTag activateFailCostTag;
        
        [SerializeField]
        private bool ignoreAbilitySystemCooldowns;
        
        [SerializeField]
        private bool ignoreAbilitySystemCosts;

        [SerializeField]
        private bool allowGameplayModEvaluationChannels;

        private GameplayEffectContext globalCachedContext;
        private GameplayEffectSpec globalCachedSpec;

        private static AbilitySystemGlobals instance;

        [MethodImpl((MethodImplOptions)256)]
        public static AbilitySystemGlobals Get()
        {
            return instance;
        }

        public static void Set(AbilitySystemGlobals newInstance)
        {
            instance = newInstance;
            instance.Init();
        }

        protected virtual void Init()
        {
            InitGlobalDatas();
            gameplayCueManager.Init();
        }

        private void InitGlobalDatas()
        {
            globalCachedContext = AllocGameplayEffectContext();
            globalCachedSpec = new GameplayEffectSpec();
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayCueManager GetGameplayCueManager()
        {
            return gameplayCueManager;
        }

        [MethodImpl((MethodImplOptions)256)]
        public virtual GameplayAbilityActorInfo AllocGameplayAbilityActorInfo()
        {
            return new GameplayAbilityActorInfo();
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public virtual GameplayEffectContext AllocGameplayEffectContext()
        {
            return new GameplayEffectContext();
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public virtual GameplayEffectContext GetGlobalCachedGameplayEffectContext()
        {
            return globalCachedContext;
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayEffectSpec GetGlobalCachedGameplayEffectSpec()
        {
            return globalCachedSpec;
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayTag GetActivateFailTagsBlockedTag()
        {
            return activateFailTagsBlockedTag;
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayTag GetActivateFailTagsMissingTag()
        {
            return activateFailTagsMissingTag;
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayTag GetActivateFailCooldownTag()
        {
            return activateFailCooldownTag;
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayTag GetActivateFailCostTag()
        {
            return activateFailCostTag;
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool ShouldIgnoreAbilitySystemCooldowns()
        {
            return ignoreAbilitySystemCooldowns;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetIgnoreAbilitySystemCooldowns(bool ignore)
        {
            ignoreAbilitySystemCooldowns = ignore;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void ToggleIgnoreAbilitySystemCooldowns()
        {
            ignoreAbilitySystemCooldowns = !ignoreAbilitySystemCooldowns;
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool ShouldIgnoreAbilitySystemCosts()
        {
            return ignoreAbilitySystemCosts;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void SetIgnoreAbilitySystemCosts(bool ignore)
        {
            ignoreAbilitySystemCosts = ignore;
        }

        [MethodImpl((MethodImplOptions)256)]
        public void ToggleIgnoreAbilitySystemCosts()
        {
            ignoreAbilitySystemCosts = !ignoreAbilitySystemCosts;
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool ShouldAllowGameplayModEvaluationChannels()
        {
            return allowGameplayModEvaluationChannels;
        }

        public virtual void Dispose()
        {
            instance = null;
        }
    }
}