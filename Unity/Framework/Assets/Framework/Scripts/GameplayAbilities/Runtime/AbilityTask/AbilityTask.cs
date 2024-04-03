using System.Runtime.CompilerServices;
using Framework.Gameplay;

namespace Framework.GameplayAbilities
{
    public delegate void AbilityTaskEventReceived(int count);
    
    public abstract class AbilityTask : GameplayTask
    {
        private GameplayAbility ability;
        private AbilitySystemComponent abilitySystemComponent;
        protected int triggerCount;
        protected int triggeredCount;

        protected static T NewAbilityTask<T>(GameplayAbility ability, string name = nameof(AbilityTask), int triggerCount = 1) where T : AbilityTask, new()
        {
            var task = NewGameplayTask<T>(name);
            task.triggerCount = triggerCount;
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
            return ability != null ? ability.GetCurrentAbilitySpecHandle() : GameplayAbilitySpecHandle.empty;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public bool ShouldBroadcastAbilityTaskEvents()
        {
            bool shouldBroadcast = ability != null && ability.IsActive();
            if (!shouldBroadcast)
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("Suppressing ability task {0},{1} broadcast", ability != null ? ability.name : "", GetName());
                }
            }

            return shouldBroadcast;
        }

        protected void AddOnceTriggeredCount()
        {
            triggeredCount += 1;
        }

        protected bool HasTriggerCount()
        {
            if (triggerCount <= 0)
            {
                return true;
            }

            return triggeredCount < triggerCount;
        }

        protected void CheckTriggerEnd()
        {
            if (!HasTriggerCount())
            {
                EndTask();
            }
        }

        protected override void OnFinish()
        {
            ability.OnTaskDeactivated(this);
        }

        protected override void OnDestroy()
        {
            ability = null;
            abilitySystemComponent = null;
            triggerCount = 0;
            triggeredCount = 0;
        }
    }
}