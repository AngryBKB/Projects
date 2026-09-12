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
            try
            {
                context.Init(parameters);
                foreach (var task in CreateBuildTasks())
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
            finally
            {
                try
                {
                    new EndTask().Run(context);
                }
                catch (Exception e)
                {
                    Log.ErrorFormat("{0} cleanup failed: {1}", typeof(EndTask), e);
                }
            }
        }

        private static IEnumerable<IBuildTask> CreateBuildTasks()
        {
            return new List<IBuildTask>(10)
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
            };
        }
    }
}