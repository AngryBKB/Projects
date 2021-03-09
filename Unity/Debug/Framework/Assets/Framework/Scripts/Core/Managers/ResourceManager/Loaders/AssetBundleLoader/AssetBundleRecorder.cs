namespace Framework.Core
{
    internal class AssetBundleRecorder
    {
        public readonly string path;
        public readonly string assetName;
        public readonly string[] assetBundleNames;

        public AssetBundleRecorder(BinaryBuffer buffer)
        {
            buffer.Read(out path);
            buffer.Read(out assetName);
            buffer.Read(out assetBundleNames);
        }
    }
}