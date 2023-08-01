using System;

namespace Framework.Editor
{
    public struct CollectAssetInfo
    {
        public string assetPath;
        public Type assetType;
        public CollectType collectType;
        public string entryPath;
        public string bundleName;
        public string[] dependAssets;
        public bool isEditor;

        public bool Compare(CollectAssetInfo info)
        {
            if (string.IsNullOrEmpty(entryPath))
            {
                return string.IsNullOrEmpty(info.entryPath);
            }

            if (string.IsNullOrEmpty(info.entryPath))
            {
                return true;
            }
            
            var count1 = 0;
            foreach (var e in entryPath)
            {
                if (e == '/' || e == '\\')
                {
                    count1 += 1;
                }
            }
            
            var count2 = 0;
            foreach (var e in info.entryPath)
            {
                if (e == '/' || e == '\\')
                {
                    count2 += 1;
                }
            }

            return count1 >= count2;
        }
    }
}