using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Editor
{
    public class AssetsBuilder
    {
        private List<IBuildTask> buildTasks;
        private readonly BuildContext context = new BuildContext();

        public void Build(BuildParameters parameters)
        {
            context.Init(parameters);
            CreateBuildTasks();

            foreach (var task in buildTasks)
            {
                try
                {
                    task.Run(context);
                }
                catch (Exception e)
                {
                    Debug.LogError($"{task.GetType()} build failed: {e}");
                    break;
                }
            }
        }

        private void CreateBuildTasks()
        {
            buildTasks = new List<IBuildTask>(10)
            {
                new PrepareTask(),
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