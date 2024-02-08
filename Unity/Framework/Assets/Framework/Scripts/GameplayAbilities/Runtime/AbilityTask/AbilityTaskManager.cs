using System.Collections.Generic;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public class AbilityTaskManager : MonoBehaviour
    {
        private static AbilityTaskManager instance;
        
        private readonly List<AbilityTask> tasks = new List<AbilityTask>();
        private readonly List<AbilityTask> pendingTasks = new List<AbilityTask>();

        private void Awake()
        {
            instance = this;
        }

        private void Update()
        {
            var deltaTime = Time.deltaTime;
            foreach (var task in tasks)
            {
                if (task.GetTickingTask())
                {
                    task.TickTask(deltaTime);
                }
            }

            var count = tasks.Count;
            foreach (var task in pendingTasks)
            {
                var state = task.GetState();
                if (state == AbilityTaskState.Finished)
                {
                    tasks.Remove(task);
                    count -= 1;
                }
                else
                {
                    tasks.Add(task);
                }
            }
            
            pendingTasks.Clear();

            if (count >= 0)
            {
                for (var i = count; i < tasks.Count; i++)
                {
                    var task = tasks[i];
                    if (task.GetState() == AbilityTaskState.Uninitialized)
                    {
                        task.TaskInitialize();
                        task.TaskActivate();
                    }
                }
            }
        }

        public void Register(AbilityTask task)
        {
            pendingTasks.Add(task);
        }

        public void Unregister(AbilityTask task)
        {
            pendingTasks.Add(task);
            task.TaskDestroy();
        }

        public static AbilityTaskManager Get()
        {
            if (instance == null)
            {
                var go = new GameObject(nameof(AbilityTaskManager));
                instance = go.AddComponent<AbilityTaskManager>();
            }
            
            return instance;
        }
    }
}