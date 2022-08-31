using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Framework.Core
{
    internal abstract class AssetLoader
    {
        protected readonly Dictionary<string, Asset> allAssets = new Dictionary<string, Asset>();
        protected readonly List<Asset> loadingAssets = new List<Asset>();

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
                    AddToLoadingAsset(asset);
                    asset.Load(async);
                }

                asset.Retain();
                return asset;
            }

            return null;
        }

        protected void AddToLoadingAsset(Asset asset)
        {
            foreach (var a in loadingAssets)
            {
                if (a.name == asset.name)
                {
                    return;
                }
            }

            loadingAssets.Add(asset);
        }

        public virtual Asset LoadScene(string path)
        {
            return null;
        }

        public virtual AsyncOperation UnloadUnusedAssets()
        {
            var assets = allAssets.Values.Where(asset => !asset.inUse).ToList();
            foreach (var asset in assets)
            {
                allAssets.Remove(asset.name);
                asset.Dispose();
            }

            var operation = Resources.UnloadUnusedAssets();
            //GC.Collect();
            return operation;
        }

        public virtual void Update()
        {
            if (loadingAssets.Count == 0)
            {
                return;
            }

            for (int i = 0; i < loadingAssets.Count; i++)
            {
                var asset = loadingAssets[i];
                if (!asset.Update())
                {
                    loadingAssets.RemoveAt(i);
                    i--;
                }
            }
        }

        public virtual void Dispose()
        {
            allAssets.Clear();
            loadingAssets.Clear();
        }
    }
}