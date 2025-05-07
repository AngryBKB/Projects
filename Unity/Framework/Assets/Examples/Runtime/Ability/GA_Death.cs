using Framework.Gameplay;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/Abilities/GA_Death", fileName = nameof(GA_Death))]
    public class GA_Death : RPGGameplayAbility
    {
        protected override void ActivateAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, in GameplayEventData eventData)
        {
            // base.ActivateAbility(handle, actorInfo, in eventData);
            if (!CheckCooldown(handle, actorInfo))
            {
                EndAbility(handle, actorInfo);
                return;
            }
            
            var payload = new GameplayEventData(RPGGameplayTags.Event_PreDeath, eventData.instigator, actorInfo.avatarActor);
            actorInfo.abilitySystemComponent.HandleGameplayEvent(in payload);
            
            ApplyCooldown(handle, actorInfo);
            SetCanBeCanceled(false);
            
            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            abilitySystemComponent.RegisterGameplayTagEvent(RPGGameplayTags.Ability_Death_Cooldown, GameplayTagEventType.NewOrRemoved, OnGameplayEffectTagCountChanged);

            abilitySystemComponent.CancelAbilities(GameplayTagContainer.Empty, GameplayTagContainer.Empty, this);
            RemoveEffect(actorInfo, RPGGameplayTags.Effect_Remove_OnDeath);
            
            StartDeath(actorInfo, eventData.instigator);
        }
        
        protected override void OnEndAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, bool wasCancelled)
        {
            actorInfo.abilitySystemComponent.UpdateGameplayAbilitySetByCallerMagnitude(handle, RPGGameplayTags.Status_Death, 0);
            RemoveEffect(actorInfo, RPGGameplayTags.Effect_Remove_OnSpawn);
            FinishDeath(actorInfo);
            //base.OnEndAbility(handle, actorInfo, wasCancelled);
        }

        public static void RemoveEffect(GameplayAbilityActorInfo actorInfo, GameplayTag gameplayTag)
        {
            var expression = GameplayTagQueryExpressionPool.Get();
            expression.AnyTagsMatch();
            expression.AddTag(gameplayTag);

            var tagQuery = GameplayTagQueryPool.Get();
            tagQuery.Build(expression);
            GameplayTagQueryExpressionPool.Release(expression);

            var effectQuery = new GameplayEffectQuery();
            effectQuery.effectTagQuery = tagQuery;
            actorInfo.abilitySystemComponent.RemoveActiveGameplayEffects(effectQuery);

            GameplayTagQueryPool.Release(tagQuery);
        }
        
        public void OnGameplayEffectTagCountChanged(GameplayTag tag, int count)
        {
            if (count <= 0)
            {
                EndAbility(currentSpecHandle, currentActorInfo);
            }
        }

        private static void StartDeath(GameplayAbilityActorInfo actorInfo, Actor instigator)
        {
            var rpgCharacter = (RPGCharacter)actorInfo.avatarActor;
            rpgCharacter.GetHealthComponent().StartDeath(instigator);
        }

        private static void FinishDeath(GameplayAbilityActorInfo actorInfo)
        {
            var rpgCharacter = (RPGCharacter)actorInfo.avatarActor;
            rpgCharacter.GetHealthComponent().FinishDeath();
        }
    }
}