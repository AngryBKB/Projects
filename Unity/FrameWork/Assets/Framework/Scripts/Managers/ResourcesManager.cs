using UnityEngine;
using Object = UnityEngine.Object;

public class ResourcesManager : Manager<ResourcesManager> {
    
    private ResourcesManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        callback?.Invoke();
    }

    public static Object Load(string path) {
        Object res = Resources.Load(path);
        if (res == null) {
            throw new LoadAssetFailedException("Object", path);
        }
        return Resources.Load(path);
    }

    public static T Load<T>(string path) where T : Object {
        T res = Resources.Load<T>(path);
        if (res == null) {
            throw new LoadAssetFailedException(typeof(T).Name, path);   
        }

        return res;
    }

    public static void Load(string path, Callback<Object> callback) {
        ResourceRequest request = Resources.LoadAsync(path);
        request.completed += operation => {
            if (request.asset == null) {
                throw new LoadAssetFailedException("Object", path);   
            }
            
            callback?.Invoke(request.asset);
        };
    }

    public static void Load<T>(string path, Callback<T> callback) where T : Object {
        ResourceRequest request = Resources.LoadAsync(path);
        request.completed += operation => {
            T res = request.asset as T;
            if (res == null) {
                throw new LoadAssetFailedException(typeof(T).Name, path);   
            }
            
            callback?.Invoke(res);
        };
    }
}