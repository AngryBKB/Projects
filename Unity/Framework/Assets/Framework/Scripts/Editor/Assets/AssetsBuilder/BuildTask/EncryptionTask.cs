using System;
using Framework.Core;
using Framework.Logger;

namespace Framework.Editor
{
    public class EncryptionTask : IBuildTask
    {
        private static byte[] tempBytes;
        
        public void Run(BuildContext context)
        {
            foreach (var info in context.buildBundleInfos.Values)
            {
                EncryptionBundleInfo(context, info);
            }
            
            tempBytes = null;
        }

        private static void EncryptionBundleInfo(BuildContext context, BuildBundleInfo info)
        {
            if (info.encryptionMethod == BundleEncryptionMethod.None)
            {
                return;
            }

            var bundlePath = PathUtility.Combine(context.buildOutputPath, info.bundleName);
            var bytes = IOUtility.ReadAllBytes(bundlePath);

            switch (info.encryptionMethod)
            {
                case BundleEncryptionMethod.FileOffset:
                {
                    var tempCount = bytes.Length + info.encryptionKey;
                    if (tempBytes == null || tempBytes.Length < tempCount)
                    {
                        tempBytes = new byte[tempCount];
                    }
                    
                    Array.Copy(bytes, 0, tempBytes, 0, Math.Min(bytes.Length, info.encryptionKey));
                    Array.Copy(bytes, 0, tempBytes, info.encryptionKey, bytes.Length);
                    IOUtility.WriteAllBytes(bundlePath, tempBytes, bytes.Length);
                }
                    break;
                case BundleEncryptionMethod.FileStream:
                {
                    for (var i = 0; i < bytes.Length; i++)
                    {
                        bytes[i] ^= info.encryptionKey;
                    }
                    
                    IOUtility.WriteAllBytes(bundlePath, bytes);
                }
                    break;
                default:
                    Log.Exception(new ArgumentOutOfRangeException());
                    break;
            }
        }
    }
}