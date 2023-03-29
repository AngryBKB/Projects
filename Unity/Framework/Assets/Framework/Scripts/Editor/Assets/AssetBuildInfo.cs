namespace Framework.Editor
{
    public struct AssetBuildInfo
    {
        public string path;
        public string entry;
        public string bundleName;

        public bool Compare(AssetBuildInfo info)
        {
            if (string.IsNullOrEmpty(entry))
            {
                return string.IsNullOrEmpty(info.entry);
            }

            if (string.IsNullOrEmpty(info.entry))
            {
                return true;
            }
            
            var count1 = 0;
            foreach (var e in entry)
            {
                if (e == '/' || e == '\\')
                {
                    count1 += 1;
                }
            }
            
            var count2 = 0;
            foreach (var e in info.entry)
            {
                if (e == '/' || e == '\\')
                {
                    count2 += 1;
                }
            }

            return count1 >= count2;
        }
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