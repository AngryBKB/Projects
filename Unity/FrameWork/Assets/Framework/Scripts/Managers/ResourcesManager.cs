using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public interface IRef {
    int Count { get; }
    void Retain();
    void Release();
}

public abstract class Ref : IRef {
    public int Count { get; private set; }

    public void Retain() {
        Count++;
    }

    public void Release() {
        if (Count == 0) {
            throw new Exception($"release ref failed! Count: {Count}!");
        }

        Count--;
        if (Count == 0) {
            OnZeroRef();
        }
    }

    protected virtual void OnZeroRef() {
        
    }
}

public class Res : Ref {
    public Object Asset { get; }
    
    public string Path { get; }

    public Res(Object asset, string path) {
        Asset = asset;
        Path = path;
    }

    protected override void OnZeroRef() {
        ResourcesManager.Unload(this);
    }
}

public class ResourcesManager : Manager<ResourcesManager> {
    private static readonly Dictionary<string, Res> sharedRes = new Dictionary<string, Res>();
    private static readonly Dictionary<string, List<object>> loadingAssets =
        new Dictionary<string, List<object>>();

//    private static readonly Queue<KeyValuePair<string, object>> waitingLoadAssets = new Queue<KeyValuePair<string, Callback<Object>>>();
    
    private ResourcesManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        callback?.Invoke();
    }

    public static Object Load(string path) {
        return Load<Object>(path);
    }

    public static T Load<T>(string path) where T : Object {
        if (!sharedRes.TryGetValue(path, out Res res)) {
            T asset = Resources.Load<T>(path);
            if (asset == null) {
                throw new LoadAssetFailedException(typeof(T).Name, path);   
            }

            res = new Res(asset, path);
            sharedRes.Add(path, res);
        }

        res.Retain();

        return res.Asset as T;
    }

    public static void Load(string path, Callback<Object> callback) {
        Load<Object>(path, callback);
    }

    public static void Load<T>(string path, Callback<T> callback) where T : Object {
        if (loadingAssets.TryGetValue(path, out var list)) {
            list.Add(callback);
            return;
        }

//        waitingLoadAssets.Enqueue(new KeyValuePair<string, Callback<Object>>(path, callback));

        if (!sharedRes.TryGetValue(path, out Res res)) {
            if (!loadingAssets.TryGetValue(path, out list)) {
                list = new List<object>();
                loadingAssets.Add(path, list);
            }

            loadingAssets[path].Add(callback);
            ResourceRequest request = Resources.LoadAsync(path);
            request.completed += operation => {
                T asset = request.asset as T;
                if (asset == null) {
                    throw new LoadAssetFailedException(typeof(T).Name, path);   
                }
                
                res = new Res(asset, path);
                sharedRes.Add(path, res);
                foreach (object obj in loadingAssets[path]) {
                    res.Retain();
                    (obj as Callback<T>)?.Invoke(res.Asset as T);
                }

                loadingAssets.Remove(path);
            };
        }
        else {
            res.Retain();
            callback?.Invoke(res.Asset as T);
        }
    }

    public static void Unload(Res res) {
        if (res.Asset is GameObject) {
            
        }
        else {
            sharedRes.Remove(res.Path);
            Resources.UnloadAsset(res.Asset);
        }
    }
}