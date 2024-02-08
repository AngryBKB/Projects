using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/CustomAbilities/GA_Ability1", fileName = nameof(GA_Ability1))]
    public class GA_Ability1 : GameplayAbility
    {
        [Space]
        [SerializeField]
        private GameplayEffect gameplayEffect;
        
        protected override void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo)
        {
            //base.ActivateAbility(handle, actorInfo);
            GameplayTagContainer? relevantTags = null;
            if (!CommitAbility(handle, actorInfo, ref relevantTags))
            {
                EndAbility(handle, actorInfo, true);
                return;
            }

            Log.Error("{0} Activate", nameof(GA_Ability1));

            var heros = FindObjectsOfType<Hero>();
            foreach (var hero in heros)
            {
                if (!hero.isPlayer)
                {
                    actorInfo.abilitySystemComponent.ApplyGameplayEffectToTarget(gameplayEffect, hero.GetAbilitySystemComponent(), GetAbilityLevel(handle, actorInfo), 1);
                }
            }
            
            EndAbility(handle, actorInfo, true);

            // var task = AbilityTask_WaitGameplayEvent.WaitGameplayEvent(this, GameplayTag.RequestGameplayTag("A"), false, true);
            // task.eventReceived += payload =>
            // {
            //     Log.Error(payload.eventTag);
            //     EndAbility(handle, actorInfo, true);
            // };
        }
    }
}