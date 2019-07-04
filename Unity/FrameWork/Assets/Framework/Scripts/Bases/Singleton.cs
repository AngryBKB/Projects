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