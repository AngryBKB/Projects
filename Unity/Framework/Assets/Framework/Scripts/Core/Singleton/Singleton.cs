using System;
using UnityEngine;

namespace Framework.Core
{
    public interface ISingleton
    {
        void Awake();
    }

    public abstract class Singleton<T> : ISingleton, IDisposable where T : Singleton<T>
    {
        protected static T instance;

        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = SingletonCreator.CreateInstance<T>();
                }

                return instance;
            }
        }
        
        public static bool hasInstance
        {
            get
            {
                return instance != null;
            }
        }

        public virtual void Awake()
        {
            
        }

        public static bool SetupInstance()
        {
            if (!hasInstance)
            {
                return Instance != null;
            }

            return true;
        }
        
        public static void TryDispose()
        {
            if (instance != null)
            {
                instance.Dispose();
            }
        }

        public virtual void Dispose()
        {
            instance = null;
        }
    }

    public abstract class MonoSingleton<T> : MonoBehaviour, ISingleton, IDisposable where T : MonoSingleton<T>
    {
        private static T instance;

        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = SingletonCreator.CreateMonoInstance<T>();
                }

                return instance;
            }
        }

        private static bool hasInstanceFlag;
        public static bool hasInstance
        {
            get
            {
                return hasInstanceFlag;
            }
        }
        
        public void Awake()
        {
            if (instance == null)
            {
                instance = this as T;
                hasInstanceFlag = true;
                Init();
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }
        
        protected virtual void Init()
        {
            
        }

        public static bool SetupInstance()
        {
            if (!hasInstance)
            {
                return Instance != null;
            }

            return true;
        }

        public static void TryDispose()
        {
            if (hasInstance)
            {
                instance.Dispose();
            }
        }

        public virtual void Dispose()
        {
            Destroy(gameObject);
        }

        protected virtual void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
                hasInstanceFlag = false;
            }
        }
    }
}