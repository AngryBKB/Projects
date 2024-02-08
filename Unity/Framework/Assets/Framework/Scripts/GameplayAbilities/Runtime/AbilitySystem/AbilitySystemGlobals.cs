using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/AbilitySystemGlobals", fileName = nameof(AbilitySystemGlobals))]
    public class AbilitySystemGlobals : ScriptableObject
    {
        public GameplayTag activateFailTagsBlockedTag;
        public GameplayTag activateFailTagsMissingTag;
        public GameplayTag activateFailCooldownTag;
        public GameplayTag activateFailCostTag;

        public bool ignoreAbilitySystemCooldowns;
        public bool ignoreAbilitySystemCosts;

        private static AbilitySystemGlobals instance;
        public static AbilitySystemGlobals Get()
        {
            if (instance == null)
            {
                instance = Resources.Load<AbilitySystemGlobals>("AbilitySystemGlobals");
            }
            
            return instance;
        }
        
        public GameplayEffectContext AllocGameplayEffectContext()
        {
            return new GameplayEffectContext();
        }
    }
}