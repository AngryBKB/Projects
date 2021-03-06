using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    internal interface ILoader
    {
        void Init();

        Asset LoadAsset(string path, bool async);

        Asset LoadScene(string path);

        AsyncOperation UnloadUnusedAssets();

        void Dispose();
    }

    internal abstract class AssetLoader : ILoader, IDisposable
    {
        protected readonly Dictionary<string, Asset> allAssets = new Dictionary<string, Asset>();
        protected readonly Dictionary<string, Asset> loadingAssets = new Dictionary<string, Asset>();

        public virtual void Init()
        {
        }

        public virtual Asset LoadAsset(string path, bool async)
        {
            if (path.StartsWith("http://") || path.StartsWith("https://"))
            {
                if (!allAssets.TryGetValue(path, out var asset))
                {
                    asset = new WebAsset(path);
                    allAssets.Add(path, asset);
                    loadingAssets[path] = asset;
                    asset.Load(async);
                }

                asset.Retain();
                return asset;
            }

            return null;
        }

        public virtual Asset LoadScene(string path)
        {
            return null;
        }

        public virtual AsyncOperation UnloadUnusedAssets()
        {
            var operation = Resources.UnloadUnusedAssets();
            //GC.Collect();
            return operation;
        }

        public virtual void Update()
        {
        }

        public virtual void Dispose()
        {
            foreach (var asset in allAssets.Values)
            {
                asset.Dispose();
            }

            allAssets.Clear();
            loadingAssets.Clear();
        }
    }
}