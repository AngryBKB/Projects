using System;
using Framework.Gameplay;
using Framework.GameplayAbilities;
using Object = UnityEngine.Object;

namespace Examples
{
    public class AbilityTask_WaitAuraEvent : AbilityTask
    {
        private RPGGameplayAbilityAuraActor auraActorClass;
        public RPGGameplayAbilityAuraActor auraActor;
        
        public event Action<Actor> onActorEnter;
        public event Action<Actor> onActorExit;
        
        public static AbilityTask_WaitAuraEvent WaitAuraEvent(GameplayAbility gameplayAbility, RPGGameplayAbilityAuraActor auraActorClass)
        {
            var task = NewAbilityTask<AbilityTask_WaitAuraEvent>(gameplayAbility, nameof(AbilityTask_WaitAuraEvent));
            task.auraActorClass = auraActorClass;
            return task;
        }
        
        protected override void OnActivate()
        {
            base.OnActivate();
            if (auraActorClass != null)
            {
                auraActor = Object.Instantiate(auraActorClass);
            }

            if (auraActor != null)
            {
                auraActor.onActorEnter += OnActorEnter;
                auraActor.onActorExit += OnActorExit;
                auraActor.Initialize(ability);
            }
        }

        private void OnActorEnter(Actor actor)
        {
            if (ShouldBroadcastAbilityTaskEvents() && onActorEnter != null)
            {
                onActorEnter.Invoke(actor);
            }
        }
        
        private void OnActorExit(Actor actor)
        {
            if (ShouldBroadcastAbilityTaskEvents() && onActorExit != null)
            {
                onActorExit.Invoke(actor);
            }
        }

        protected override void OnFinish()
        {
            onActorEnter = null;
            onActorExit = null;
            base.OnFinish();
        }

        protected override void OnDestroy()
        {
            if (auraActor != null)
            {
                Object.Destroy(auraActor.gameObject);
                auraActor = null;
            }
            
            base.OnDestroy();
        }
    }
}