using UnityEngine;
using Object = UnityEngine.Object;

public class ResourcesManager : Manager<ResourcesManager> {
    
    private ResourcesManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        callback?.Invoke();
    }

    public static Object Load(string path) {
        return Resources.Load(path);
    }

    public static T Load<T>(string path) where T : Object {
        return Resources.Load<T>(path);
    }

    public static void Load(string path, Callback<Object> callback) {
        ResourceRequest request = Resources.LoadAsync(path);
        request.completed += operation => callback?.Invoke(request.asset);
    }

    public static void Load<T>(string path, Callback<T> callback) where T : Object {
        ResourceRequest request = Resources.LoadAsync(path);
        request.completed += operation => callback?.Invoke(request.asset as T);
    }
}