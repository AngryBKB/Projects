namespace Framework.Core
{
    public struct AssetsCatalog : IBinaryBufferSerializer, IBinaryBufferDeserializer
    {
        public const string AssetsCatalogName = nameof(AssetsCatalog);
        public const string AssetsCatalogTempName = AssetsCatalogName + ".tmp";
        public const string AssetsCatalogHashName = AssetsCatalogName + ".hash";
        public string version;
        public AssetCatalog[] catalogs;

        public void OnSerialize(BinaryBuffer buffer)
        {
            buffer.Write(version);
            if (catalogs != null)
            {
                buffer.Write(catalogs.Length);
                foreach (var catalog in catalogs)
                {
                    buffer.Write(catalog.id);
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

            buffer.Read(out version);
            buffer.Read(out int count);
            catalogs = new AssetCatalog[count];
            for (var i = 0; i < count; i++)
            {
                buffer.Read(out int id);
                buffer.Read(out string name);
                buffer.Read(out string hash);
                buffer.Read(out int size);
                catalogs[i] = new AssetCatalog(id, name, hash, size);
            }
        }

        public void Dispose()
        {
            version = null;
            catalogs = null;
        }
    }

    public struct AssetCatalog
    {
        public readonly int id;
        public readonly string name;
        public readonly string hash;
        public readonly int size;

        public AssetCatalog(int id, string name, string hash, int size)
        {
            this.id = id;
            this.name = name;
            this.hash = hash;
            this.size = size;
        }
    }
}