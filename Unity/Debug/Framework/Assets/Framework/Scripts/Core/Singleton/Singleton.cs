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

        public virtual void Awake()
        {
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

        public virtual void Dispose()
        {
            instance = null;
            Destroy(gameObject);
        }
    }
}