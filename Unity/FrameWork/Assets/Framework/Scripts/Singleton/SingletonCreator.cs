using System;
using System.Linq;
using System.Reflection;
using UnityEngine;

public static class SingletonCreator {
    public static T CreateInstance<T>() where T : class, ISingleton {
        ConstructorInfo constructorInfo = typeof(T).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).First(ctr => ctr.GetParameters().Length == 0);
        if (constructorInfo == null) {
            throw new Exception("Non-Public Constructor() not found in " + typeof(T));
        }

        T instance = constructorInfo.Invoke(null) as T;
        if (instance == null) {
            throw new Exception("Invoke constructor failed: " + typeof(T));
        }
        
        instance.OnSingletonInit();
        return instance;
    }

    public static T CreateMonoInstance<T>() where T : MonoBehaviour, ISingleton {
        T instance = UnityEngine.Object.FindObjectOfType<T>();
        if (instance == null) {
            GameObject go = new GameObject("SingletonOf" + typeof(T).Name);
            UnityEngine.Object.DontDestroyOnLoad(go);
            instance = go.AddComponent<T>();
        }

        instance.OnSingletonInit();
        return instance;
    }
}