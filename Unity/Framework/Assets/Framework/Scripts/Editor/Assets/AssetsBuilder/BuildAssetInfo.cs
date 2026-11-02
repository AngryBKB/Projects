using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Core;
using Framework.Pool;

namespace Framework.Editor
{
    public class BuildAssetInfo
    {
        public string assetPath;
        public Type assetType;
        public CollectType collectType = CollectType.MainCollect;
        public string loadName;
        public string bundleName;
        public List<BuildAssetInfo> dependAssetInfos;
        public List<BuildAssetInfo> referenceAsstInfos;

        private string[] bundleNames;
        public string[] referenceBundleName
        {
            get
            {
                if (bundleNames == null && referenceAsstInfos != null && referenceAsstInfos.Count > 0)
                {
                    var temp = HashSetPool<string>.Get();
                    foreach (var info in referenceAsstInfos)
                    {
                        temp.Add(info.bundleName);
                    }

                    bundleNames = temp.ToArray();
                    HashSetPool<string>.Release(temp);
                }

                return bundleNames;
            }
        }

        public string referenceKey
        {
            get
            {
                var names = referenceBundleName;
                if (names != null && names.Length > 0)
                {
                    Array.Sort(names, string.CompareOrdinal);
                    using var builder = StringBuilderEx.Get();;
                    foreach (var name in names)
                    {
                        builder.AppendFormat("{0}{1}", name, name.Length);
                    }

                    return builder.ToString();
                }
                
                return "";
            }
        }

        public bool canBuild
        {
            get
            {
                return collectType == CollectType.MainCollect || referenceBundleName != null && referenceBundleName.Length > 0;
            }
        }

        public void AddDependAssetInfo(BuildAssetInfo info)
        {
            if (dependAssetInfos == null)
            {
                dependAssetInfos = new List<BuildAssetInfo>();
            }
            
            dependAssetInfos.Add(info);
        }
        
        public void AddReferenceAssetInfo(BuildAssetInfo info)
        {
            if (referenceAsstInfos == null)
            {
                referenceAsstInfos = new List<BuildAssetInfo>();
            }

            referenceAsstInfos.Add(info);
            bundleNames = null;
        }
    }
}