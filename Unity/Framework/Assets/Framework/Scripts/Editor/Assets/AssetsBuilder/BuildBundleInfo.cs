using System;
using System.Collections.Generic;
using Framework.Core;
using UnityEditor;

namespace Framework.Editor
{
    public struct BuildBundleInfo
    {
        public string bundleName;
        public int fileSize;
        public BundleEncryptionMethod encryptionMethod;
        public byte encryptionKey;
        public string fileHash;
        public List<BuildAssetInfo> assetInfos;

        public string[] assetNames
        {
            get
            {
                if (assetInfos == null)
                {
                    return Array.Empty<string>();
                }

                var count = assetInfos.Count;
                var names = new string[count];
                for (var i = 0; i < count; i++)
                {
                    names[i] = assetInfos[i].assetPath;
                }
                
                return names;
            }
        }

        public void AddBuildAssetInfo(BuildAssetInfo assetInfo)
        {
            if (assetInfos == null)
            {
                assetInfos = new List<BuildAssetInfo>();
            }

            assetInfos.Add(assetInfo);
        }

        public AssetBundleBuild CreatePipelineBuild(BuildContext context)
        {
            var build = new AssetBundleBuild
            {
                assetBundleName = bundleName,
                assetNames = assetNames,
                assetBundleVariant = context.assetSettings.GetAssetBundleVariant(),
            };

            return build;
        }

        public void UpdateBundleName(string name)
        {
            if (name == bundleName)
            {
                return;
            }
            
            bundleName = name;

            if (assetInfos != null)
            {
                var count = assetInfos.Count;
                for (var i = 0; i < count; i++)
                {
                    assetInfos[i].bundleName = name;
                }
            }
        }
    }
}