using System;
using System.IO;
using System.Linq;
using Framework.Core;

namespace Framework.Editor
{
    public class UpdateBundleTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var infos = context.buildBundleInfos.Values.ToArray();
            context.buildBundleInfos.Clear();

            var count = infos.Length;
            for (var i = 0; i < count; i++)
            {
                var info = UpdateBundleInfo(context, infos[i]);
                context.buildBundleInfos.Add(info.bundleName, info);
            }
            
            IOUtility.CopyFile(PathUtility.Combine(context.buildPipelinePath, AssetSettings.AssetsLinkXmlFile), PathUtility.Combine(context.buildOutputPath, AssetSettings.AssetsLinkXmlFile));
        }

        private static BuildBundleInfo UpdateBundleInfo(BuildContext context, BuildBundleInfo info)
        {
            var bundlePath = PathUtility.Combine(context.buildPipelinePath, info.bundleName);
            var fileInfo = new FileInfo(bundlePath);
            info.fileSize = (int)fileInfo.Length;
            info.fileHash = HashUtility.MD5Value(fileInfo);

            var assetSettings = context.assetSettings;
            info.encryptionMethod = assetSettings.encryptionMethod;
            info.encryptionKey = assetSettings.encryptionKey;

            switch (assetSettings.bundleNamingMethod)
            {
                case BundleNamingMethod.BundleName:

                    break;
                case BundleNamingMethod.HashOfBundleName:
                {
                    info.UpdateBundleName(HashUtility.MD5Value(info.bundleName));
                }
                    break;
                case BundleNamingMethod.HashOfBundleFile:
                {
                    info.UpdateBundleName(info.fileHash);
                }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            var bundlePath2 = PathUtility.Combine(context.buildOutputPath, info.bundleName);
            IOUtility.CopyFile(bundlePath, bundlePath2);

            return info;
        }
    }
}