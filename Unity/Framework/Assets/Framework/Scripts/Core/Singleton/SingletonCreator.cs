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
            var type = typeof(T);
            var constructorInfo = type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).FirstOrDefault(ctr => ctr.GetParameters().Length == 0);
            if (constructorInfo == null)
            {
                throw new Exception($"Constructor() not found in {type.FullName}");
            }

            if (!(constructorInfo.Invoke(null) is T instance))
            {
                throw new Exception($"Invoke constructor failed: {type.FullName}");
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
                go.AddComponent<XDontDestroy>();
                instance = go.AddComponent<T>();
            }

            return instance;
        }
    }
}