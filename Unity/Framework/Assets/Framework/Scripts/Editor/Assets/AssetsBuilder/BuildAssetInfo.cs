using System;
using System.Collections.Generic;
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
                    var ns = ListPool<string>.Get();
                    foreach (var info in referenceAsstInfos)
                    {
                        if (!ns.Contains(info.bundleName))
                        {
                            ns.Add(info.bundleName);
                        }
                    }

                    bundleNames = ns.ToArray();
                    ListPool<string>.Release(ns);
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
                    var builder = StringUtility.GetSharedStringBuilder();
                    foreach (var name in names)
                    {
                        builder.Append(name);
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