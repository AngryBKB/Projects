using UnityEngine;

public interface ISingleton {
    void OnSingletonInit();
}

public abstract class Singleton<T> : ISingleton where T : Singleton<T> {
    private static T instance;

    public static T Instance {
        get { return instance ?? (instance = SingletonCreator.CreateInstance<T>()); }
    }

    public virtual void OnSingletonInit() {
        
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