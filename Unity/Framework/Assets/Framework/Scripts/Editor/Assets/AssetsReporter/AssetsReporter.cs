using System;
using Framework.Core;
using UnityEditor;

namespace Framework.Editor
{
    public class AssetsReporter : IBinaryBufferSerializer, IBinaryBufferDeserializer
    {
        public const string AssetsReporterName = nameof(AssetsReporter);
        
        public long startTime;
        public int buildTime;
        public BuildTarget buildTarget;
        public BundleNamingMethod namingMethod;
        public BundleEncryptionMethod encryptionMethod;
        public byte encryptionKey;
        public BuildAssetBundleOptions bundleOptions;
        public AssetsManifest assetsManifest;

        public string GetStartTime()
        {
            return new DateTime(startTime).ToString("yyyy/MM/dd hh:mm:ss");
        }

        public string GetBuildTime()
        {
            var s = buildTime * 0.0000001;
            return $"{s:F}s";
        }
        
        public void OnSerialize(BinaryBuffer buffer)
        {
            buffer.Write(startTime);
            buffer.Write(buildTime);
            buffer.Write((int)buildTarget);
            buffer.Write((int)namingMethod);
            buffer.Write((int)encryptionMethod);
            buffer.Write(encryptionKey);
            buffer.Write((int)bundleOptions);
            assetsManifest.OnSerialize(buffer);
        }

        public void OnDeserialize(BinaryBuffer buffer)
        {
            buffer.Read(out startTime);
            buffer.Read(out buildTime);
            buildTarget = (BuildTarget)buffer.ReadInt();
            namingMethod = (BundleNamingMethod)buffer.ReadInt();
            encryptionMethod = (BundleEncryptionMethod)buffer.ReadInt();
            buffer.Read(out encryptionKey);
            bundleOptions = (BuildAssetBundleOptions)buffer.ReadInt();

            assetsManifest = new AssetsManifest();
            assetsManifest.OnDeserialize(buffer);
        }
    }
}