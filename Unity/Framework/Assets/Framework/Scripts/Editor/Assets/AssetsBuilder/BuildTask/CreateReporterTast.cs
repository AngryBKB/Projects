using Framework.Core;

namespace Framework.Editor
{
    public class CreateReporterTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var reporter = new AssetsReporter
            {
                startTime = context.startTime,
                buildTime = context.buildTime,
                buildTarget = context.buildParameters.buildTarget,
                namingMethod = context.assetSettings.bundleNamingMethod,
                encryptionMethod = context.assetSettings.encryptionMethod,
                encryptionKey = context.assetSettings.encryptionKey,
                bundleOptions = context.assetSettings.assetBundleOptions,
                assetsManifest = context.assetsManifest
            };

            var buffer = new BinaryBuffer(1024); 
            reporter.OnSerialize(buffer);

            var path = $"{context.buildOutputPath}/{AssetsReporter.AssetsReporterName}.bytes";
            IOUtility.WriteAllBytes(path, buffer);
        }
    }
}