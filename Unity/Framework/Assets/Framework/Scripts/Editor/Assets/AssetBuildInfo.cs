namespace Framework.Editor
{
    public struct AssetBuildInfo
    {
        public string path;
        public string entry;
        public string bundleName;
    }

    public enum AssetPackMode
    {
        Group,
        File,
        Folder,
        Entry,
        TopSubEntry,
        Editor,
    }

    public enum AssetBundleNamingMode
    {
        BundleName,
        HashOfBundleName,
    }
}