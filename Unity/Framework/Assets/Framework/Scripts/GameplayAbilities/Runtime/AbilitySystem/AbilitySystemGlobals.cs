using System.Runtime.CompilerServices;
using Framework.GameplayTags;
using Framework.Pool;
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

        private ResettableRef<GameplayEffectContext> globalCachedContext;
        private ResettableRef<GameplayEffectSpec> globalCachedSpec;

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
            globalCachedContext = new ResettableRef<GameplayEffectContext>(AllocGameplayEffectContext());
            globalCachedSpec = new ResettableRef<GameplayEffectSpec>(new GameplayEffectSpec());
        }

        internal GameplayAbility CreateGameplayAbilityInstance(GameplayAbility gameplayAbility)
        {
            if (gameplayAbility != null)
            {
                var newInstance = OnCreateGameplayAbilityInstance(gameplayAbility);
                newInstance.OnCreateFromInstance();
                
                return newInstance;
            }

            return null;
        }

        protected virtual GameplayAbility OnCreateGameplayAbilityInstance(GameplayAbility gameplayAbility)
        {
            return Instantiate(gameplayAbility);
        }
        
        internal void DestroyGameplayAbilityInstance(GameplayAbility gameplayAbility)
        {
            if (gameplayAbility != null && gameplayAbility.IsInstance)
            {
                gameplayAbility.OnDestroyFromInstance();
                OnDestroyGameplayAbilityInstance(gameplayAbility);
            }
        }

        protected virtual void OnDestroyGameplayAbilityInstance(GameplayAbility gameplayAbility)
        {
            Destroy(gameplayAbility);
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
        
        // public virtual GameplayEffectSpec AllocGameplayEffectSpec()
        // {
        //     //return new GameplayEffectSpec();
        //     return null;
        // }
        //
        // public virtual void DeallocateGameplayEffectSpec(GameplayEffectSpec spec)
        // {
        //     //ReferencePool<GameplayEffectSpec>.Release(spec);
        // }
        
        [MethodImpl((MethodImplOptions)256)]
        public ResettableRef<GameplayEffectContext> GetGlobalCachedGameplayEffectContext()
        {
            if (globalCachedContext.isUsing)
            {
                return new ResettableRef<GameplayEffectContext>(AllocGameplayEffectContext());
            }

            globalCachedContext.isUsing = true;
            return globalCachedContext;
        }

        [MethodImpl((MethodImplOptions)256)]
        public ResettableRef<GameplayEffectSpec> GetGlobalCachedGameplayEffectSpec()
        {
            if (globalCachedSpec.isUsing)
            {
                return new ResettableRef<GameplayEffectSpec>(new GameplayEffectSpec());
            }

            globalCachedSpec.isUsing = true;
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