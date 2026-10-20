using System;

namespace Framework.Core
{
    public readonly struct AssetScope : IDisposable
    {
        public Asset asset { get; }

        public AssetScope(Asset asset)
        {
            this.asset = asset;
        }

        public void Dispose()
        {
            asset?.Release();
        }
    }
}