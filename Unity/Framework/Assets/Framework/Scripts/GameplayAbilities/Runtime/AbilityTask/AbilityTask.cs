using System.Runtime.CompilerServices;

namespace Framework.GameplayAbilities
{
    public abstract class AbilityTask
    {
        private string name;
        private AbilityTaskState state = AbilityTaskState.Uninitialized;
        private GameplayAbility ability;
        private AbilitySystemComponent abilitySystemComponent;
        protected bool tickingTask;

        protected AbilityTask()
        {
            tickingTask = false;
        }

        protected static T NewAbilityTask<T>(GameplayAbility ability, string name = "") where T : AbilityTask, new()
        {
            var task = new T
            {
                ability = ability,
                name = name
            };

            AbilityTaskManager.Get().Register(task);
            return task;
        }

        public void TaskInitialize()
        {
            if (state != AbilityTaskState.Uninitialized)
            {
                return;
            }
            
            var actorInfo = ability.GetCurrentActorInfo();
            if (actorInfo != null)
            {
                SetAbilitySystemComponent(actorInfo.abilitySystemComponent);
            }

            state = AbilityTaskState.AwaitingActivation;
        }

        public void TaskActivate()
        {
            if (state != AbilityTaskState.AwaitingActivation)
            {
                return;
            }
            
            ability.OnTaskActivated(this);
            state = AbilityTaskState.Active;
            OnActivate();
        }

        protected virtual void OnActivate()
        {
            
        }

        public void TickTask(float deltaTime)
        {
            if (state == AbilityTaskState.Active)
            {
                OnTick(deltaTime);
            }
        }

        protected virtual void OnTick(float deltaTime)
        {
            
        }

        public void EndTask()
        {
            if (state != AbilityTaskState.Finished)
            {
                AbilityTaskManager.Get().Unregister(this);
            }
        }

        public void PauseTask()
        {
            if (state == AbilityTaskState.Active)
            {
                state = AbilityTaskState.Paused;
            }
        }

        public void UnpauseTask()
        {
            if (state == AbilityTaskState.Paused)
            {
                state = AbilityTaskState.Active;
            }
        }

        public void TaskDestroy()
        {
            if (state != AbilityTaskState.Finished)
            {
                OnDestroy();
                ability.OnTaskDeactivated(this);
                state = AbilityTaskState.Finished;
            }
        }
        
        protected virtual void OnDestroy()
        {
            
        }

        [MethodImpl((MethodImplOptions)256)]
        public AbilityTaskState GetState()
        {
            return state;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public bool GetTickingTask()
        {
            return tickingTask;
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
                    AbilitySystemLog.Warning("Suppressing ability task {0},{1} broadcsat", ability != null ? ability.name : "", name);
                }
            }

            return shouldBroadcast;
        }
    }
    
    public enum AbilityTaskState
    {
        Uninitialized,
        AwaitingActivation,
        Paused,
        Active,
        Finished
    };
}