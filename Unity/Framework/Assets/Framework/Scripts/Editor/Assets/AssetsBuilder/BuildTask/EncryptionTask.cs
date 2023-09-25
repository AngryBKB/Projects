using System;
using Framework.Core;

namespace Framework.Editor
{
    public class EncryptionTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            foreach (var info in context.buildBundleInfos.Values)
            {
                EncryptionBundleInfo(context, info);
            }
        }

        private static void EncryptionBundleInfo(BuildContext context, BuildBundleInfo info)
        {
            if (context.assetSettings.encryptionMethod == BundleEncryptionMethod.None)
            {
                return;
            }

            var bundlePath = IOUtility.Combine(context.buildOutputPath, info.bundleName);
            var bytes = IOUtility.ReadAllBytes(bundlePath);

            switch (context.assetSettings.encryptionMethod)
            {
                case BundleEncryptionMethod.FileOffset:
                {
                    var temps = new byte[bytes.Length + info.encryptionKey];
                    Array.Copy(bytes, 0, temps, info.encryptionKey, bytes.Length);
                    bytes = temps;
                }
                    break;
                case BundleEncryptionMethod.FileStream:
                {
                    for (var i = 0; i < bytes.Length; i++)
                    {
                        bytes[i] ^= info.encryptionKey;
                    }
                }
                    break;
                case BundleEncryptionMethod.None:
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            IOUtility.WriteAllBytes(bundlePath, bytes);
        }
    }
}