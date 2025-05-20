using Framework.Gameplay;
using Framework.GameplayAbilities;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Collider))]
    public class RPGEffectActor : Actor, IAbilitySystemInterface
    {
        public RPGGameplayEffectSet[] gameplayEffects;
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.TryGetComponent(out Actor actor))
            {
                OnActorEnter(actor);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.TryGetComponent(out Actor actor))
            {
                OnActorLeave(actor);
            }
        }

        protected virtual void OnActorEnter(Actor actor)
        {
            Log.Warning($"actor enter:{actor}", actor);
            
            var abilitySystemComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(actor);
            if (abilitySystemComponent == null)
            {
                return;
            }
            
            foreach (var gameplayEffect in gameplayEffects)
            {
                var context = AbilitySystemGlobals.Get().AllocGameplayEffectContext();
                context.AddInstigator(this, this);
                context.SetSource(this);
                
                var gameplayEffectSpecHandle = abilitySystemComponent.MakeOutgoingSpec(gameplayEffect.effect, gameplayEffect.level, new GameplayEffectContextHandle(context), gameplayEffect.stacks);
                abilitySystemComponent.ApplyGameplayEffectSpecToSelf(gameplayEffectSpecHandle.Get());
            }
        }

        protected virtual void OnActorLeave(Actor actor)
        {
            Log.Warning($"actor leave:{actor}", actor);
            
            var abilitySystemComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(actor);
            if (abilitySystemComponent == null)
            {
                return;
            }
            
            foreach (var gameplayEffect in gameplayEffects)
            {
                abilitySystemComponent.RemoveActiveGameplayEffects(gameplayEffect.effect);
            }
        }

        public AbilitySystemComponent GetAbilitySystemComponent()
        {
            return null;
        }
    }
}