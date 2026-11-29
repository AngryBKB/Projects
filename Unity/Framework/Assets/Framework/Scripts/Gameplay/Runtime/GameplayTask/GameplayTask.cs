using System.Runtime.CompilerServices;

namespace Framework.Gameplay
{
    public abstract class GameplayTask
    {
        protected string name;
        protected internal GameplayTaskState state = GameplayTaskState.Uninitialized;
        protected bool tickingTask;
        
        protected static T NewGameplayTask<T>(string name = nameof(GameplayTask)) where T : GameplayTask, new()
        {
            var task = GameplayTaskManager.Get().NewGameplayTask<T>(name);
            return task;
        }

        internal void Initialize()
        {
            if (state != GameplayTaskState.Uninitialized)
            {
                return;
            }

            state = GameplayTaskState.AwaitingActivation;
            OnInitialize();
        }

        protected virtual void OnInitialize()
        {
            
        }

        internal void Activate()
        {
            if (state != GameplayTaskState.AwaitingActivation)
            {
                return;
            }
          
            state = GameplayTaskState.Active;
            OnActivate();
        }

        protected virtual void OnActivate()
        {
            
        }

        internal void Tick(float deltaTime)
        {
            OnTick(deltaTime);
        }

        protected virtual void OnTick(float deltaTime)
        {
            
        }

        public void Pause()
        {
            if (state == GameplayTaskState.Active)
            {
                state = GameplayTaskState.Paused;
                OnPause();
            }
        }

        protected virtual void OnPause()
        {
            
        }

        public void Unpause()
        {
            if (state == GameplayTaskState.Paused)
            {
                state = GameplayTaskState.Active;
                OnUnpause();
            }
        }

        protected virtual void OnUnpause()
        {
            
        }

        internal void Finish()
        {
            if (state != GameplayTaskState.Finished)
            {
                state = GameplayTaskState.Finished;
                OnFinish();
            }
        }
        
        protected virtual void OnFinish()
        {
            
        }

        public void Destroy()
        {
            OnDestroy();
            name = null;
            state = GameplayTaskState.Finished;
            tickingTask = false;
        }

        protected virtual void OnDestroy()
        {
            
        }

        public void EndTask()
        {
            if (state != GameplayTaskState.Finished)
            {
                if (GameplayTaskManager.hasInstance)
                {
                    GameplayTaskManager.Get().Unregister(this);
                }
            }
        }

        [MethodImpl((MethodImplOptions)256)]
        public GameplayTaskState GetState()
        {
            return state;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public bool CanTickingTask()
        {
            return tickingTask && state == GameplayTaskState.Active;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public bool GetTickingTask()
        {
            return tickingTask;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetTickingTask(bool newTikingTask)
        {
            tickingTask = newTikingTask;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public string GetName()
        {
            return name;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public void SetName(string newName)
        {
            name = newName;
        }
    }
}