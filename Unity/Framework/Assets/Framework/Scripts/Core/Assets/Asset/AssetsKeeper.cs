using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public class AssetsKeeper : MonoBehaviour
    {
        private readonly List<Asset> assets = new List<Asset>();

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
        }
    }
}