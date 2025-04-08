using Framework.Gameplay;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Collider))]
    public class RPGEffectActor : Actor
    {
        public RPGGameplayEffectSet[] gameplayEffects;
        
        private void OnCollisionEnter(Collision other)
        {
            var actor = other.gameObject.GetComponent<Actor>();
            var abilitySystemComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(actor);
            if (abilitySystemComponent == null)
            {
                return;
            }
            
            foreach (var gameplayEffect in gameplayEffects)
            {
                var gameplayEffectContextHandle = abilitySystemComponent.MakeEffectContext();
                gameplayEffectContextHandle.SetSource(this);

                var gameplayEffectSpecHandle = abilitySystemComponent.MakeOutgoingSpec(gameplayEffect.effect, gameplayEffect.level, gameplayEffectContextHandle, gameplayEffect.stacks);
                abilitySystemComponent.ApplyGameplayEffectSpecToSelf(gameplayEffectSpecHandle.Get());
            }
        }
    }
}