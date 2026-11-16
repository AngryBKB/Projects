using System.Collections.Generic;
using Framework.Pool;
using Object = UnityEngine.Object;

namespace Framework.Core
{
    public class AssetsMapper : Singleton<AssetsMapper>
    {
        private readonly Dictionary<Asset, Dictionary<string, Object>> assetsMap = new Dictionary<Asset, Dictionary<string, Object>>();

        private Dictionary<string, Object> CreateAssetMap(Asset asset)
        {
            if (asset.isError)
            {
                return null;
            }
            
            var allAssets = asset.allAssets;
            if (allAssets == null)
            {
                return null;
            }

            var count = allAssets.Length;
            if (count == 0)
            {
                return null;
            }

            var assetMap = DictionaryPool.Get<string, Object>();
            for (var i = 0; i < count; i++)
            {
                var obj = allAssets[i];
                assetMap[obj.name] = obj;
            }

            return assetMap;
        }

        public bool FindAsset<T>(Asset asset, string name, out T obj) where T : Object
        {
            obj = null;
            if (!assetsMap.TryGetValue(asset, out var assetMap))
            {
                assetMap = CreateAssetMap(asset);
                if (assetMap == null)
                {
                    return false;
                }
                
                assetsMap.Add(asset, assetMap);
            }

            if (assetMap.TryGetValue(name, out var o) && o is T t)
            {
                obj = t;
                return true;
            }
            
            return false;
        }

        public void RemoveAsset(Asset asset)
        {
            if (assetsMap.Remove(asset, out var assetMap))
            {
                DictionaryPool.Release(assetMap);
            }
        }

        public override void Dispose()
        {
            foreach (var assetMap in assetsMap.Values)
            {
                DictionaryPool.Release(assetMap);
            }
            
            assetsMap.Clear();
            base.Dispose();
        }
    }
}