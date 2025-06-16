using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public class AssetReferenceHolder : MonoSingleton<AssetReferenceHolder>
    {
        [SerializeField]
        private float interval = 5;

        private float timer;
        private readonly List<AssetReference> assets = new List<AssetReference>();

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= interval)
            {
                timer = 0;
                for (var i = assets.Count - 1; i >= 0; i--)
                {
                    var asset = assets[i];
                    if (asset.holder == null)
                    {
                        assets.RemoveAt(i);
                        asset.asset.Release();
                    }
                }
            }
        }

        public void AddReference(Asset asset, Object holder)
        {
            assets.Add(new AssetReference(asset, holder));
        }
        
        public void Clear()
        {
            for (var i = assets.Count - 1; i >= 0; i--)
            {
                var asset = assets[i];
                if (asset.holder == null)
                {
                    asset.asset.Release();
                }
            }
            
            assets.Clear();
        }
        
        public readonly struct AssetReference
        {
            public readonly Asset asset;
            public readonly Object holder;
            
            public AssetReference(Asset asset, Object holder)
            {
                this.asset = asset;
                this.holder = holder;
            }
        }
    }
}