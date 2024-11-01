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
            
            ApplyCooldown(handle, actorInfo);
            SetCanBeCanceled(false);
            
            RemoveEffect(actorInfo, RPGGameplayTags.Effect_Remove_OnDeath);
            actorInfo.abilitySystemComponent.CancelAllAbilities(this);
            StartDeath(actorInfo);
            
            actorInfo.abilitySystemComponent.RegisterGameplayTagEvent(RPGGameplayTags.Ability_Death_Cooldown, GameplayTagEventType.NewOrRemoved, OnGameplayEffectTagCountChanged);
        }
        
        protected override void OnEndAbility(GameplayAbilitySpecHandle handle, GameplayAbilityActorInfo actorInfo, bool wasCancelled)
        {
            RemoveEffect(actorInfo, RPGGameplayTags.Effect_Remove_OnSpawn);
            FinishDeath(actorInfo);
            //base.OnEndAbility(handle, actorInfo, wasCancelled);
        }

        private void RemoveEffect(GameplayAbilityActorInfo actorInfo, GameplayTag gameplayTag)
        {
            var abilitySystemComponent = actorInfo.abilitySystemComponent;
            abilitySystemComponent.CancelAbilities(GameplayTagContainer.Empty, GameplayTagContainer.Empty, this);

            var expression = GameplayTagQueryExpressionPool.Get();
            expression.AnyTagsMatch();
            expression.AddTag(gameplayTag);

            var tagQuery = GameplayTagQueryPool.Get();
            tagQuery.Build(expression);
            GameplayTagQueryExpressionPool.Release(expression);

            var effectQuery = new GameplayEffectQuery();
            effectQuery.effectTagQuery = tagQuery;
            abilitySystemComponent.RemoveActiveGameplayEffects(effectQuery);

            GameplayTagQueryPool.Release(tagQuery);
        }
        
        public void OnGameplayEffectTagCountChanged(GameplayTag tag, int count)
        {
            if (count <= 0)
            {
                EndAbility(currentSpecHandle, currentActorInfo);
            }
        }

        private static void StartDeath(GameplayAbilityActorInfo actorInfo)
        {
            var actor = actorInfo.avatarActor;
            if (actor.TryGetComponent<RPGCharacterHealthComponent>(out var healthComponent))
            {
                healthComponent.StartDeath();
            }
        }

        private static void FinishDeath(GameplayAbilityActorInfo actorInfo)
        {
            var actor = actorInfo.avatarActor;
            if (actor.TryGetComponent<RPGCharacterHealthComponent>(out var healthComponent))
            {
                healthComponent.FinishDeath();
            }
        }
    }
}