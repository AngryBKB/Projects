using System;
using UnityEngine;
using System.Collections.Generic;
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
        ResourcesManager.Instance.Unload(this);
    }
}

public class ResourcesManager : Manager<ResourcesManager> {
    private bool isLoadingAsset;
    private readonly Dictionary<string, Res> sharedRes = new Dictionary<string, Res>();
    private readonly Queue<AssetInfo> waitingLoadAssets = new Queue<AssetInfo>();
    
    private ResourcesManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        callback?.Invoke();
    }

    private Object LoadAsset(string path) {
        if (string.IsNullOrEmpty(path)) {
            throw new ArgumentNullException();
        }
        
        return LoadAsset<Object>(path);
    }

    private T LoadAsset<T>(string path) where T : Object {
        if (string.IsNullOrEmpty(path)) {
            throw new ArgumentNullException();
        }
        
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

    private void LoadAsset(string path, Callback<Object> callback) {
        if (string.IsNullOrEmpty(path) || callback == null) {
            throw new ArgumentNullException();
        }
        
        LoadAsset<Object>(path, callback);
    }

    private void LoadAsset<T>(string path, Callback<Object> callback) where T : Object {
        if (string.IsNullOrEmpty(path) || callback == null) {
            throw new ArgumentNullException();
        }
        
        waitingLoadAssets.Enqueue(new AssetInfo(path, typeof(T), callback));
        DoLoad();
    }

    private void DoLoad() {
        if (isLoadingAsset || waitingLoadAssets.Count == 0) {
            return;
        }
        
        isLoadingAsset = true;
        var assetInfo = waitingLoadAssets.Dequeue();
        if (!sharedRes.TryGetValue(assetInfo.Path, out Res res)) {
            ResourceRequest request = Resources.LoadAsync(assetInfo.Path);
            request.completed += operation => {
                Object asset = (Object)Convert.ChangeType(request.asset, assetInfo.Type);
                if (asset == null) {
                    throw new LoadAssetFailedException(assetInfo.Type.Name, assetInfo.Path);
                }

                res = new Res(request.asset, assetInfo.Path);
                sharedRes.Add(assetInfo.Path, res);

                EndLoad(res, assetInfo.Callback);
            };
        }
        else {
            EndLoad(res, assetInfo.Callback);
        }
    }

    private void EndLoad(Res res, Callback<Object> callback) {
        res.Retain();
        callback?.Invoke(res.Asset);
        isLoadingAsset = false;
        
        DoLoad();
    }

    public static Object Load(string path) {
        return Instance.LoadAsset(path);
    }

    public static T Load<T>(string path) where T : Object {
        return Instance.LoadAsset<T>(path);
    }

    public static void Load(string path, Callback<Object> callback) {
        Instance.LoadAsset(path, callback);
    }

    public static void Load<T>(string path, Callback<Object> callback) where T : Object {
        Instance.LoadAsset<T>(path, callback);
    }
    
    private class AssetInfo {
        public readonly string Path;
        public readonly Type Type;
        public readonly Callback<Object> Callback;

        public AssetInfo(string path, Type type, Callback<Object> callback) {
            Path = path;
            Type = type;
            Callback = callback;
        }
    }

    public override void Dispose() {
        isLoadingAsset = false;
        waitingLoadAssets.Clear();
        sharedRes.Clear();
        
        base.Dispose();
    }

    public void Unload(Res res) {
        if (res.Asset is GameObject) {
            
        }
        else {
            sharedRes.Remove(res.Path);
            Resources.UnloadAsset(res.Asset);
        }
    }
}