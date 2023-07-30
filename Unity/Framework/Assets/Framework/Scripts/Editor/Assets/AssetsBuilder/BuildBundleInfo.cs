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
                
                var names = new string[assetInfos.Count];
                for (var i = 0; i < assetInfos.Count; i++)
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
                assetBundleVariant = context.assetSettings.assetBundleVariant,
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
                for (var i = 0; i < assetInfos.Count; i++)
                {
                    var info = assetInfos[i];
                    info.bundleName = name;
                    assetInfos[i] = info;
                }
            }
        }
    }
}