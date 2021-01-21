using System;
using UnityEngine;

namespace Framework.Core {
    public interface IDispose {
        void Dispose();
    }
    
    public interface ISingleton : IDispose {
        void Init();
    }

    public abstract class Singleton<T> : ISingleton where T : Singleton<T> {
        private static T instance;

        public static T Instance {
            get {
                if (instance == null) {
                    instance = SingletonCreator.CreateInstance<T>();
                }

                return instance;
            }
        }

        public virtual void Init() {
        
        }

        public virtual void Dispose() {
            instance = null;
        }
    }

    public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T> {
        private static T instance;

        public static T Instance {
            get {
                if (instance == null) {
                    instance = SingletonCreator.CreateMonoInstance<T>();
                }

                return instance;
            }
        }
    }
}