using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public class AssetsKeeper : MonoBehaviour
    {
        private readonly HashSet<Asset> assets = new HashSet<Asset>();

        public void Add(Asset asset)
        {
            assets.Add(asset);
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