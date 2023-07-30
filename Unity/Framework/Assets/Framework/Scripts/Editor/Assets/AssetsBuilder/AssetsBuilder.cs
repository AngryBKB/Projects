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
                    Debug.LogError($"build failed: {e}");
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
                new UpdateBundleTask(),
                new EncryptionTask(),
                new CreateManifestTask(),
                new EndTask(),
            };
        }
    }
}