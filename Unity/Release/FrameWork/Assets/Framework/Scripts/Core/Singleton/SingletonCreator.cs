using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Framework.Core
{
    public static class SingletonCreator
    {
        public static T CreateInstance<T>() where T : class, ISingleton
        {
            var constructorInfo = typeof(T)
                .GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
                .FirstOrDefault(ctr => ctr.GetParameters().Length == 0);
            if (constructorInfo == null)
            {
                throw new Exception($"[Singleton Creator:CreateInstance] Constructor() not found in {typeof(T)}");
            }

            if (!(constructorInfo.Invoke(null) is T instance))
            {
                throw new Exception($"[Singleton Creator:CreateInstance] Invoke constructor failed: {typeof(T)}");
            }

            instance.Awake();
            return instance;
        }

        public static T CreateMonoInstance<T>() where T : MonoBehaviour
        {
            var instance = UnityEngine.Object.FindObjectOfType<T>();
            if (instance == null)
            {
                var go = new GameObject(typeof(T).Name);
#if UNITY_EDITOR
                if (Application.isPlaying)
                {
                    UnityEngine.Object.DontDestroyOnLoad(go);
                }
#else
                UnityEngine.Object.DontDestroyOnLoad(go);
#endif

                instance = go.AddComponent<T>();
            }

            return instance;
        }
    }
}