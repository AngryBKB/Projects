using System;
using System.Collections.Generic;
using UnityEngine;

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
                    Debug.LogError($"{task.GetType()} build failed: {e}");
                    break;
                }
            }
        }

        private static List<IBuildTask> CreateBuildTasks()
        {
            return new List<IBuildTask>(10)
            {
                new PrepareTask(),
                new CompileUpdateDllTask(),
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