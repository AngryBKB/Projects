using System;
using System.IO;
using System.Linq;
using Framework.Core;
using Framework.Cryptography;
using Framework.Hash;

namespace Framework.Editor
{
    public class UpdateBundleTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var infos = context.buildBundleInfos.Values.ToArray();
            context.buildBundleInfos.Clear();
            
            foreach (var info in infos)
            {
                UpdateBundleInfo(context, info);
                context.buildBundleInfos.Add(info.bundleName, info);
            }

            var sourceLinkXmlPath = PathUtility.Combine(context.buildPipelinePath, AssetSettings.AssetsLinkXmlFile);
            var destLinkXmlPath = PathUtility.Combine(context.buildOutputPath, AssetSettings.AssetsLinkXmlFile);
            IOUtility.CopyFile(sourceLinkXmlPath, destLinkXmlPath);
        }

        private static void UpdateBundleInfo(BuildContext context, BuildBundleInfo info)
        {
            var bundlePath = PathUtility.Combine(context.buildPipelinePath, info.bundleName);
            var fileInfo = new FileInfo(bundlePath);
            info.size = (int)fileInfo.Length;
            info.crc = Crc32Utility.Value(fileInfo);

            var assetSettings = context.assetSettings;
            info.encryptionMethod = assetSettings.encryptionMethod;
            info.encryptionKey = assetSettings.encryptionKey;

            switch (assetSettings.bundleNamingMethod)
            {
                case BundleNamingMethod.BundleName:
                {
                    
                }
                    break;
                case BundleNamingMethod.HashOfBundleName:
                {
                    info.UpdateBundleName(MD5Utility.Value(info.bundleName));
                }
                    break;
                case BundleNamingMethod.HashOfBundleFile:
                {
                    info.UpdateBundleName(MD5Utility.Value(fileInfo));
                }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            var outputBundlePath = PathUtility.Combine(context.buildOutputPath, info.bundleName);
            IOUtility.CopyFile(bundlePath, outputBundlePath);
        }
    }
}