using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Framework.Core {
    public static class SingletonCreator {
        public static T CreateInstance<T>() where T : class, ISingleton {
            ConstructorInfo constructorInfo = typeof(T).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).FirstOrDefault(ctr => ctr.GetParameters().Length == 0);
            if (constructorInfo == null) {
                throw new Exception("[Singleton Creator:CreateInstance] Non-Public Constructor() not found in " + typeof(T));
            }

            if (!(constructorInfo.Invoke(null) is T instance)) {
                throw new Exception("[Singleton Creator:CreateInstance] Invoke constructor failed: " + typeof(T));
            }
        
            instance.OnSingletonInit();
            return instance;
        }

        public static T CreateMonoInstance<T>() where T : MonoBehaviour {
            T instance = UnityEngine.Object.FindObjectOfType<T>();
            if (instance == null) {
                GameObject go = new GameObject("SingletonOf" + typeof(T).Name);
                UnityEngine.Object.DontDestroyOnLoad(go);
                instance = go.AddComponent<T>();
            }
        
            return instance;
        }
    }
}