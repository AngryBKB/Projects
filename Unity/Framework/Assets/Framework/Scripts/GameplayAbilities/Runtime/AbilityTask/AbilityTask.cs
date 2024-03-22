using System.Runtime.CompilerServices;
using Framework.Gameplay;

namespace Framework.GameplayAbilities
{
    public abstract class AbilityTask : GameplayTask
    {
        private GameplayAbility ability;
        private AbilitySystemComponent abilitySystemComponent;

        protected static T NewAbilityTask<T>(GameplayAbility ability, string name = nameof(AbilityTask)) where T : AbilityTask, new()
        {
            var task = NewGameplayTask<T>(name);
            task.ability = ability;
            
            return task;
        }

        protected override void OnInitialize()
        {
            var actorInfo = ability.GetCurrentActorInfo();
            if (actorInfo != null)
            {
                SetAbilitySystemComponent(actorInfo.abilitySystemComponent);
            }
        }

        protected override void OnActivate()
        {
            base.OnActivate();
            ability.OnTaskActivated(this);
        }

        protected override void OnDestroy()
        {
            ability.OnTaskDeactivated(this);
            base.OnDestroy();
        }

        protected override void OnDispose()
        {
            ability = null;
            abilitySystemComponent = null;
            base.OnDispose();
        }

        [MethodImpl((MethodImplOptions)256)]
        public AbilitySystemComponent GetAbilitySystemComponent()
        {
            return abilitySystemComponent;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetAbilitySystemComponent(AbilitySystemComponent inAbilitySystemComponent)
        {
            abilitySystemComponent = inAbilitySystemComponent;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetAbilityActor(Actor actor)
        {
            abilitySystemComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(actor);
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public GameplayAbilitySpecHandle GetAbilitySpecHandle()
        {
            return ability != null ? ability.GetCurrentAbilitySpechandle() : GameplayAbilitySpecHandle.empty;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public bool ShouldBroadcastAbilityTaskEvents()
        {
            bool shouldBroadcast = ability != null && ability.IsActive();
            if (!shouldBroadcast)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("Suppressing ability task {0},{1} broadcsat", ability != null ? ability.name : "", GetName());
                }
            }

            return shouldBroadcast;
        }
    }
}