using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Pool;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/Abilities/GA_Reincarnation", fileName = nameof(GA_Reincarnation))]
    public class GA_Reincarnation : RPGGameplayAbility
    {
        [SerializeField]
        public GameplayEffect effect;
        
        public GA_Reincarnation()
        {
            if (abilityTriggers == null)
            {
                abilityTriggers = new AbilityTriggerData[1];
                
                var abilityTriggerData = new AbilityTriggerData();
                abilityTriggerData.triggerTag = new GameplayTag("Event.Death.Pre");
                abilityTriggerData.triggerSource = GameplayAbilityTriggerSource.GameplayEvent;

                abilityTriggers[0] = abilityTriggerData;
            }
        }

        protected override void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            if (!CommitAbility(handle, actorInfo))
            {
                EndAbility(handle, actorInfo);
                return;
            }

            var effectHandle = ApplyGameplayEffectToOwner(handle, actorInfo, effect, GetAbilityLevel(handle, actorInfo));
            
            var abilities = ListPool<GameplayAbilitySpecHandle>.Get();
            actorInfo.abilitySystemComponent.FindAllAbilitiesWithTag(abilities, RPGGameplayTags.Ability_Death);
            if (abilities.Count > 0)
            {
                var effectTime = actorInfo.abilitySystemComponent.GetActiveGameplayEffectRemaining(effectHandle);
                actorInfo.abilitySystemComponent.UpdateGameplayAbilitySetByCallerMagnitude(abilities[0], RPGGameplayTags.Status_Death, effectTime);
            }
            
            ListPool<GameplayAbilitySpecHandle>.Release(abilities);

            EndAbility(handle, actorInfo);
        }
    }
}