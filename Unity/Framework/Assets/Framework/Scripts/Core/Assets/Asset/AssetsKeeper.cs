using System.Collections.Generic;
using Framework.Pool;
using UnityEngine;

namespace Framework.Core
{
    public class AssetsKeeper : MonoBehaviour
    {
        private List<Asset> assets;

        private void Awake()
        {
            assets = ListPool.Get<Asset>();
        }

        public void Add(Asset asset)
        {
            asset.Retain();
            assets.Add(asset);
        }

        public void Remove(Asset asset)
        {
            if (assets.Remove(asset))
            {
                asset.Release();
            }
        }

        public void Release()
        {
            foreach (var asset in assets)
            {
                asset.Release();
            }
            
            assets.Clear();
        }

        private void OnDestroy()
        {
            Release();
            
            ListPool.Release(assets);
            assets = null;
        }
    }
}