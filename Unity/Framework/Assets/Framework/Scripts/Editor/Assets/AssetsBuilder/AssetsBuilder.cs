using System;
using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Editor
{
    public class AssetsBuilder
    {
        private readonly BuildContext context = new BuildContext();

        public void Build(BuildParameters parameters)
        {
            context.Init(parameters);
            var buildTasks = CreateBuildTasks();

            foreach (var task in buildTasks)
            {
                try
                {
                    task.Run(context);
                }
                catch (Exception e)
                {
                    Log.ErrorFormat("{0} build failed: {1}", task.GetType(), e);
                    break;
                }
            }
        }

        private static IEnumerable<IBuildTask> CreateBuildTasks()
        {
            return new List<IBuildTask>(11)
            {
                new PrepareTask(),
                new BuildAssemblyTask(),
                new CollectAssetTask(),
                new BuildAssetTask(),
                new VerifyBuildTask(),
                new UpdateBundleTask(),
                new EncryptionTask(),
                new CreateLinkTask(),
                new CreateManifestTask(),
                new CreateReporterTask(),
                new EndTask(),
            };
        }
    }
}