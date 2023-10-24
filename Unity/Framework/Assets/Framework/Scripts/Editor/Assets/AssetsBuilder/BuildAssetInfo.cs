using System;
using System.Collections.Generic;
using UnityEditor;

namespace Framework.Editor
{
    public class BuildAssetInfo
    {
        public string assetPath;
        public Type assetType;
        public CollectType collectType;
        public string loadPath;
        public string bundleName;
        public BuildAssetInfo[] dependAssetInfos;
        public List<BuildAssetInfo> refrenceAsstInfos;

        private string[] bundleNames;
        public string[] refrenceBundleName
        {
            get
            {
                if (bundleNames == null && refrenceAsstInfos != null && refrenceAsstInfos.Count > 0)
                {
                    var ns = ListPool<string>.Get();
                    foreach (var info in refrenceAsstInfos)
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

        public bool canBuild
        {
            get
            {
                return collectType == CollectType.MainCollect || refrenceBundleName != null && refrenceBundleName.Length > 0;
            }
        }

        public void AddDependeAssetInfo(BuildAssetInfo info)
        {
            if (dependAssetInfos == null)
            {
                dependAssetInfos = new BuildAssetInfo[1];
                dependAssetInfos[0] = info;
            }
            else
            {
                ArrayUtility.Add(ref dependAssetInfos, info);
            }
        }

        public void AddRefrenceAssetInfo(BuildAssetInfo info)
        {
            if (refrenceAsstInfos == null)
            {
                refrenceAsstInfos = new List<BuildAssetInfo>();
            }

            if (!refrenceAsstInfos.Contains(info))
            {
                refrenceAsstInfos.Add(info);
                bundleNames = null;
            }
        }
    }
}