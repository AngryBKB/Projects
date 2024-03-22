using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/Abilities/GA_Granted", fileName = nameof(GA_Granted))]
    public class GA_Granted : RPGGameplayAbility
    {
        protected override void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            //base.ActivateAbility(handle, actorInfo, eventData);
            if (!CommitAbility(handle, actorInfo))
            {
                EndAbility(handle, actorInfo);
                return;
            }
            
            var task = AbilityTask_WaitDelay.WaitDelay(this, 5);
            task.onFinishEvent += () =>
            {
                EndAbility(handle, actorInfo);
            };
        }
    }
}