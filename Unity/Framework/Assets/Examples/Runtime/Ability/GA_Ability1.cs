using Framework.GameplayAbilities;
using Framework.Logger;
using UnityEngine;
using LogType = Framework.Logger.LogType;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/Abilities/GA_Ability1", fileName = nameof(GA_Ability1))]
    public class GA_Ability1 : RPGGameplayAbility
    {
        [Space]
        [SerializeField]
        private GameplayEffect[] gameplayEffects;
        
        protected override void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            //base.ActivateAbility(handle, actorInfo);
            if (!CommitAbility(handle, actorInfo))
            {
                EndAbility(handle, actorInfo);
                return;
            }

            if (Log.IsLogTypeAllowed(LogType.Error))
            {
                Log.ErrorFormat("{0} Activate", nameof(GA_Ability1));
            }

            var characters = FindObjectsOfType<RPGCharacter>();
            foreach (var character in characters)
            {
                if (!character.isPlayer)
                {
                    foreach (var gameplayEffect in gameplayEffects)
                    {
                        actorInfo.abilitySystemComponent.ApplyGameplayEffectToTarget(gameplayEffect, character.GetAbilitySystemComponent(), GetAbilityLevel(handle, actorInfo), 1);
                    }
                }
            }

            EndAbility(handle, actorInfo);

            // var task = AbilityTask_WaitGameplayEvent.WaitGameplayEvent(this, GameplayTag.RequestGameplayTag("A"), false, true);
            // task.eventReceived += payload =>
            // {
            //     Log.Error(payload.eventTag);
            //     EndAbility(handle, actorInfo, true);
            // };
        }
    }
}