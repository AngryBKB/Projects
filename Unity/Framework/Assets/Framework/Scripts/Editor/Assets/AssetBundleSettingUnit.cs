using System;

namespace Framework.Editor
{
    [Serializable]
    public class AssetBundleSettingUnit
    {
        public string path;
        public LabelType label;
        
        public AssetBundleSettingUnit(string path, LabelType label)
        {
            this.path = path;
            this.label = label;
        }
    }
}