using UnityEngine;

namespace Framework.Core
{
    public class AssetKeeper : MonoBehaviour
    {
        private Asset asset;

        public void Init(Asset ast)
        {
            asset = ast;
        }

        private void OnDestroy()
        {
            asset.Release();
        }
    }
}