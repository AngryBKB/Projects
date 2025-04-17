using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/RPGAbilitySystemGlobals", fileName = nameof(RPGAbilitySystemGlobals))]
    public class RPGAbilitySystemGlobals : AbilitySystemGlobals
    {
        [SerializeField]
        private bool useGameplayAbilityPool = true;
        
        protected override GameplayAbility OnCreateGameplayAbilityInstance(GameplayAbility gameplayAbility)
        {
            if (useGameplayAbilityPool)
            {
                return RPGGameplayAbilityPool.GetInstance().Get(gameplayAbility);
            }

            return base.OnCreateGameplayAbilityInstance(gameplayAbility);
        }

        protected override void OnDestroyGameplayAbilityInstance(GameplayAbility gameplayAbility)
        {
            if (useGameplayAbilityPool)
            {
                RPGGameplayAbilityPool.GetInstance().Release(gameplayAbility);
                return;
            }

            base.OnDestroyGameplayAbilityInstance(gameplayAbility);
        }
    }
}