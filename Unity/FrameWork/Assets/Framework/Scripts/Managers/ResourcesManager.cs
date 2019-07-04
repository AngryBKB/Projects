using System;
using System.Collections;
using UnityEngine;
using Object = UnityEngine.Object;

public class ResourcesManager : ManagerBase<ResourcesManager> {
    
    private ResourcesManager() {
    }

    public static Object Load(string path) {
        return Resources.Load(path);
    }

    public static T Load<T>(string path) where T : Object {
        return Resources.Load<T>(path);
    }

    public static void Load(string path, Action<Object> callback) {
        ResourceRequest request = Resources.LoadAsync(path);
        request.completed += operation => callback?.Invoke(request.asset);
    }

    public static void Load<T>(string path, Action<T> callback) where T : Object {
        ResourceRequest request = Resources.LoadAsync(path);
        request.completed += operation => callback?.Invoke(request.asset as T);
    }

//    public static ResourceRequest LoadAsync(string path) {
//        return Resources.LoadAsync(path);
//    }
//
//    public static ResourceRequest LoadAsync<T>(string path) where T : Object {
//        return Resources.LoadAsync<T>(path);
//    }
}