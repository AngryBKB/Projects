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
                compressMethod = context.assetSettings.compressMethod,
                assetsManifest = context.assetsManifest
            };

            using var holder = BinaryBufferPool.GetHolder();
            var buffer = holder.buffer; 
            reporter.OnSerialize(buffer);

            var path = PathUtility.Combine(context.buildOutputPath, AssetsReporter.AssetsReporterFile);
            IOUtility.WriteAllBytes(path, buffer);
        }
    }
}