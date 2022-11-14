namespace Framework.Core
{
    public struct AssetsCatalog : IBinaryBufferSerializer, IBinaryBufferDeserializer
    {
        public const string AssetsCatalogName = nameof(AssetsCatalog);
        public const string AssetsCatalogDownloadTempName = AssetsCatalogName + ".downloadtemp";
        public AssetCatalog[] catalogs;

        public bool hasResult
        {
            get
            {
                return catalogs != null && catalogs.Length > 0;
            }
        }

        public void OnSerialize(BinaryBuffer buffer)
        {
            if (catalogs != null)
            {
                buffer.Write(catalogs.Length);
                foreach (var catalog in catalogs)
                {
                    buffer.Write(catalog.name);
                    buffer.Write(catalog.hash);
                    buffer.Write(catalog.size);
                }
            }
            else
            {
                buffer.Write(0);
            }
        }

        public void OnDeserialize(BinaryBuffer buffer)
        {
            if (!buffer.CanRead())
            {
                return;
            }
            
            buffer.Read(out int count);
            catalogs = new AssetCatalog[count];
            for (var i = 0; i < count; i++)
            {
                buffer.Read(out string name);
                buffer.Read(out string hash);
                buffer.Read(out int size);
                catalogs[i] = new AssetCatalog(name, hash, size);
            }
        }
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