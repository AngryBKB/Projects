using Framework.Core;
using UnityEditor;

namespace Framework.Editor
{
    public class AssetsReporter : IBinaryBufferSerializer, IBinaryBufferDeserializer
    {
        public int startTime;
        public int buildTime;
        public BuildTarget buildTarget;
        public BundleNamingMethod namingMethod;
        public BundleEncryptionMethod encryptionMethod;
        public byte encryptionKey;
        public BuildAssetBundleOptions bundleOptions;
        public readonly AssetsManifest assetsManifest = new AssetsManifest();
        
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
            assetsManifest.OnDeserialize(buffer);
        }
    }
}