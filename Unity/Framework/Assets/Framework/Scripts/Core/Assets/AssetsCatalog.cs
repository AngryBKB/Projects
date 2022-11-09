namespace Framework.Core
{
    public struct AssetsCatalog
    {
        public AssetCatalog[] catalogs;
    }

    public struct AssetCatalog
    {
        public readonly string name;
        public readonly string hash;
        public readonly int size;

        public AssetCatalog(string name, string hash, int size)
        {
            this.name = name;
            this.hash = hash;
            this.size = size;
        }
    }
}