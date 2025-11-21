using Framework.Gameplay;
using Framework.GameplayAbilities;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public class RPGEffectActor : Actor, IAbilitySystemInterface
    {
        public RPGEffectActorExecutingPolicy policy = RPGEffectActorExecutingPolicy.Trigger;
        public RPGEffectActorTriggerPolicy triggerPolicy = RPGEffectActorTriggerPolicy.ApplyGameplayEffectOnEnter | RPGEffectActorTriggerPolicy.RemoveGameplayEffectOnLeave;
        public float radius = 1;
        public float interval = 1;
        public RPGGameplayEffectSet[] gameplayEffects;

        private float tick;
        private static readonly Collider[] results = new Collider[32];
        
        public enum RPGEffectActorExecutingPolicy
        {
            Trigger,
            Overlap,
        }

        [System.Flags]
        public enum RPGEffectActorTriggerPolicy
        {
            ApplyGameplayEffectOnEnter = 1 << 0,
            ApplyGameplayEffectOnStay = 1 << 1,
            ApplyGameplayEffectOnLeave = 1 << 2,
            RemoveGameplayEffectOnLeave = 1 << 3,
        }

        private void Update()
        {
            if (policy != RPGEffectActorExecutingPolicy.Overlap)
            {
                return;
            }

            tick += Time.deltaTime;
            if (tick >= interval)
            {
                tick -= interval;
                
                var count = Physics.OverlapSphereNonAlloc(transform.position, radius, results);
                for (var i = 0; i < count; i++)
                {
                    if (results[i].TryGetComponent(out Actor actor))
                    {
                        OnActorOverlap(actor);
                    }
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (policy != RPGEffectActorExecutingPolicy.Trigger)
            {
                return;
            }
            
            if (other.gameObject.TryGetComponent(out Actor actor))
            {
                OnActorEnter(actor);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (policy != RPGEffectActorExecutingPolicy.Trigger)
            {
                return;
            }
            
            if (other.gameObject.TryGetComponent(out Actor actor))
            {
                OnActorStay(actor);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (policy != RPGEffectActorExecutingPolicy.Trigger)
            {
                return;
            }
            
            if (other.gameObject.TryGetComponent(out Actor actor))
            {
                OnActorLeave(actor);
            }
        }

        protected virtual void OnActorEnter(Actor actor)
        {
            Log.Debug($"actor enter:{actor}", actor);
            if ((triggerPolicy & RPGEffectActorTriggerPolicy.ApplyGameplayEffectOnEnter) != 0)
            {
                ApplyGameplayEffectToActor(actor);
            }
        }

        protected virtual void OnActorStay(Actor actor)
        {
            Log.Debug($"actor stay:{actor}", actor);
            if ((triggerPolicy & RPGEffectActorTriggerPolicy.ApplyGameplayEffectOnStay) != 0)
            {
                ApplyGameplayEffectToActor(actor);
            }
        }
        
        protected virtual void OnActorLeave(Actor actor)
        {
            Log.Debug($"actor leave:{actor}", actor);

            if ((triggerPolicy & RPGEffectActorTriggerPolicy.RemoveGameplayEffectOnLeave) != 0)
            {
                RemoveGameplayEffectFromActor(actor);
            }

            if ((triggerPolicy & RPGEffectActorTriggerPolicy.ApplyGameplayEffectOnLeave) != 0)
            {
                ApplyGameplayEffectToActor(actor);
            }
        }

        protected virtual void OnActorOverlap(Actor actor)
        {
            Log.Debug($"actor overlap:{actor}", actor);
            ApplyGameplayEffectToActor(actor);
        }

        private void ApplyGameplayEffectToActor(Actor actor)
        {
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

        private void RemoveGameplayEffectFromActor(Actor actor)
        {
            var abilitySystemComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(actor);
            if (abilitySystemComponent == null)
            {
                return;
            }
            
            foreach (var gameplayEffect in gameplayEffects)
            {
                abilitySystemComponent.RemoveActiveGameplayEffects(gameplayEffect.effect, this, gameplayEffect.stacks);
            }
        }

        // public AbilitySystemComponent GetAbilitySystemComponent()
        // {
        //     return null;
        // }
    }
}