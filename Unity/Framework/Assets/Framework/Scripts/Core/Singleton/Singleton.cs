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
        private static T instance;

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

    public abstract class MonoSingleton<T> : MonoBehaviour, IDisposable where T : MonoSingleton<T>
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

        public static bool hasInstance
        {
            get
            {
                return instance != null;
            }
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
            Destroy(gameObject);
        }

        protected virtual void OnDestroy()
        {
            instance = null;
        }
    }

    public abstract class MonoSingletonNoCreate<T> : MonoBehaviour where T: MonoSingletonNoCreate<T>
    {
        private static T instance;

        public static T Instance
        {
            get
            {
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

        protected virtual void Awake()
        {
            if (instance == null)
            {
                instance = this as T;
                Init();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        protected virtual void Init()
        {
            
        }

        protected virtual void OnDestroy()
        {
            if (instance != null && instance == this)
            {
                instance = null;
            }
        }
    }
}