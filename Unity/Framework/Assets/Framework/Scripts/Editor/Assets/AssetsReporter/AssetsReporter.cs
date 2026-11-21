using System;
using Framework.Core;
using UnityEditor;
using Framework.Core.Extension;
using Framework.Buffers;

namespace Framework.Editor
{
    public class AssetsReporter : IBinaryBufferSerializer, IBinaryBufferDeserializer
    {
        public const string AssetsReporterName = nameof(AssetsReporter);
        public const string AssetsReporterFile = AssetsReporterName + ".bytes";
        
        public long startTime;
        public long buildTime;
        public BuildTarget buildTarget;
        public BundleNamingMethod namingMethod;
        public BundleEncryptionMethod encryptionMethod;
        public byte encryptionKey;
        public CompressMethod compressMethod;
        public AssetsManifest assetsManifest;

        public string GetStartTime()
        {
            return new DateTime(startTime).ToString("yyyy/MM/dd HH:mm:ss");
        }

        public string GetBuildTime()
        {
            var s = (int)(buildTime * 0.0000001);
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
            buffer.Write((int)compressMethod);
            assetsManifest.OnSerialize(buffer);
        }

        public void OnDeserialize(BinaryBuffer buffer)
        {
            buffer.Read(out startTime);
            buffer.Read(out buildTime);
            buildTarget = (BuildTarget)buffer.Read<int>();
            namingMethod = (BundleNamingMethod)buffer.Read<int>();
            encryptionMethod = (BundleEncryptionMethod)buffer.Read<int>();
            buffer.Read(out encryptionKey);
            compressMethod = (CompressMethod)buffer.Read<int>();

            assetsManifest = new AssetsManifest();
            assetsManifest.OnDeserialize(buffer);
        }
    }
}