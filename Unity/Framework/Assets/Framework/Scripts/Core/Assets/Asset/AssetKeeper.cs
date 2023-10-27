using UnityEngine;

namespace Framework.Core
{
    public class AssetKeeper : MonoBehaviour
    {
        private Asset asset;

        public void Set(Asset inAsset)
        {
            if (asset != null)
            {
                asset.Release();
            }
            
            asset = inAsset;
            asset.Retain();
        }

        public void Release()
        {
            if (asset != null)
            {
                asset.Release();
                asset = null;
            }
        }

        private void OnDestroy()
        {
            Release();
        }
    }
}