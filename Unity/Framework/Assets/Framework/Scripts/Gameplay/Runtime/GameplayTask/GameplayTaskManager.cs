using System;
using System.Collections.Generic;
using UnityEngine;
using Framework.Extension;

namespace Framework.Gameplay
{
    public class GameplayTaskManager : MonoBehaviour, IScopeLockable
    {
        private static GameplayTaskManager instance;

        [SerializeField]
        private bool useCache = true;
        public int scopeLockCount { get; set; }
        private readonly List<GameplayTask> tasks = new List<GameplayTask>(32);
        private int pendingRemoves;
        private readonly List<GameplayTask> pendingAddTasks = new List<GameplayTask>(32);

        private Dictionary<Type, List<GameplayTask>> cachedTasks;

        public static bool hasInstance
        {
            get
            {
                return instance != null;
            }
        }

        private void Awake()
        {
            instance = this;
            if (useCache)
            {
                cachedTasks = new Dictionary<Type, List<GameplayTask>>(32);
            }
        }

        internal T NewGameplayTask<T>(string taskName, bool register = true) where T : GameplayTask, new()
        {
            if (!GetInCache<T>(out var t))
            {
                t = new T();
            }

            t.state = GameplayTaskState.Uninitialized;
            t.SetName(taskName);
            if (register)
            {
                Register(t);
            }
            
            return t;
        }

        private void Update()
        {
            using var locker = new ScopeLocker(this);
            
            var deltaTime = Time.deltaTime;
            for (var i = 0; i < tasks.Count; i++)
            {
                var task = tasks[i];
                var state = task.GetState();
                if (state == GameplayTaskState.Uninitialized)
                {
                    task.Initialize();
                    task.Activate();
                }
                else if (task.CanTickingTask())
                {
                    task.Tick(deltaTime);
                }
            }
        }

        public void Register(GameplayTask task)
        {
            if (this.IsLocked())
            {
                pendingAddTasks.Add(task);
            }
            else
            {
                tasks.Add(task);
            }
        }

        public void Unregister(GameplayTask task)
        {
            task.Finish();
            if (this.IsLocked())
            {
                pendingRemoves += 1;
            }
            else
            {
                tasks.Remove(task);
                task.Destroy();

                PutInCache(task);
            }
        }

        private bool GetInCache<T>(out T t) where T : GameplayTask
        {
            if (useCache)
            {
                var type = typeof(T);
                if (cachedTasks.TryGetValue(type, out var ts))
                {
                    var count = ts.Count;
                    if (count > 0)
                    {
                        var last = count - 1;
                        t = ts[last] as T;
                        if (t != null)
                        {
                            ts.RemoveAt(last);
                        }

                        return true;
                    }
                }
            }

            t = null;
            return false;
        }

        private void PutInCache(GameplayTask task)
        {
            if (!useCache)
            {
                return;
            }
            
            var type = task.GetType();
            if (!cachedTasks.TryGetValue(type, out var ts))
            {
                ts = new List<GameplayTask>(32);
                cachedTasks.Add(type, ts);
            }

            ts.Add(task);
        }

        public static GameplayTaskManager Get()
        {
            if (instance == null)
            {
                var go = new GameObject(nameof(GameplayTaskManager));
                go.hideFlags = HideFlags.NotEditable;
                instance = go.AddComponent<GameplayTaskManager>();
            }
            
            return instance;
        }

        public void OnLocked()
        {
            
        }

        public void OnUnlocked()
        {
            if (pendingAddTasks.Count > 0)
            {
                foreach (var task in pendingAddTasks)
                {
                    if (task.GetState() == GameplayTaskState.Finished)
                    {
                        task.Destroy();
                        pendingRemoves -= 1;
                        PutInCache(task);
                    }
                    else
                    {
                        tasks.Add(task);
                    }
                }
                
                pendingAddTasks.Clear();
            }
            
            if (pendingRemoves > 0)
            {
                for (var i = tasks.Count - 1; i >= 0 && pendingRemoves > 0; i--)
                {
                    var task = tasks[i];
                    if (task.GetState() == GameplayTaskState.Finished)
                    {
                        tasks.RemoveAtSwap(i);
                        task.Destroy();
                        pendingRemoves -= 1;
                        PutInCache(task);
                    }
                }
            }
            
            if (pendingRemoves != 0)
            {
                if (GameplayLog.IsErrorAllowed())
                {
                    GameplayLog.Error("GameplayTaskManager has {0} pending removes after a scope lock removal", pendingRemoves);
                }
                
                pendingRemoves = 0;
            }
        }
    }
}