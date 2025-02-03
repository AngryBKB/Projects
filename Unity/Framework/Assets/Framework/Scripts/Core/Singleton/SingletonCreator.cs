using System;
using System.Linq;
using System.Reflection;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core
{
    public static class SingletonCreator
    {
        private static Transform monoSingletonRoot;
        
        public static void Setup()
        {
            var go = new GameObject("MonoSingletons");
            monoSingletonRoot = go.transform;
        }
        
        public static T CreateInstance<T>() where T : class, ISingleton
        {
            var type = typeof(T);
            var constructorInfo = type.GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).FirstOrDefault(ctr => ctr.GetParameters().Length == 0);

            var name = type.FullName;
            if (constructorInfo == null)
            {
                throw new Exception($"Constructor() not found in {name}");
            }

            if (!(constructorInfo.Invoke(null) is T instance))
            {
                throw new Exception($"Invoke constructor failed: {name}");
            }

            instance.Awake();
            Log.DebugFormat("Create Instance:{0}", name);
            return instance;
        }

        public static T CreateMonoInstance<T>() where T : MonoBehaviour
        {
            var instance = UnityEngine.Object.FindObjectOfType<T>();
            if (instance == null)
            {
                var name = typeof(T).Name;
                var go = new GameObject(name);
                go.transform.SetParent(monoSingletonRoot);
                instance = go.AddComponent<T>();
                
                Log.DebugFormat("Create Mono Instance:{0}", name);
            }

            return instance;
        }
    }
}