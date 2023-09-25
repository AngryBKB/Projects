using System;
using System.IO;
using System.Linq;
using System.Text;
using Framework.Core;

namespace Framework.Editor
{
    public class UpdateBundleTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var infos = context.buildBundleInfos.Values.ToArray();
            for (var i = 0; i < infos.Length; i++)
            {
                var info = infos[i];
                context.buildBundleInfos.Remove(info.bundleName);

                UpdateBundleInfo(context, ref info);
                context.buildBundleInfos.Add(info.bundleName, info);
            }
        }

        private static void UpdateBundleInfo(BuildContext context, ref BuildBundleInfo info)
        {
            var bundlePath = IOUtility.Combine(context.buildPipelinePath, info.bundleName);
            var fileInfo = new FileInfo(bundlePath);
            info.fileSize = (int)fileInfo.Length;
            info.fileHash = HashUtility.MD5Value(fileInfo);
            info.encryptionMethod = context.assetSettings.encryptionMethod;
            info.encryptionKey = context.assetSettings.encryptionKey;

            switch (context.assetSettings.bundleNamingMethod)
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

            var bundlePath2 = IOUtility.Combine(context.buildOutputPath, info.bundleName);
            IOUtility.CopyFile(bundlePath, bundlePath2);
        }
    }
}