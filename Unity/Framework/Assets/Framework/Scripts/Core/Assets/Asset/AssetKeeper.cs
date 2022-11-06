using UnityEngine;

namespace Framework.Core
{
    public class AssetKeeper : MonoBehaviour
    {
        private Asset asset;

        public void Init(Asset inAsset)
        {
            asset = inAsset;
        }

        private void OnDestroy()
        {
            asset?.Release();
        }
    }
}