using Framework.Core;
using Framework.Pool;
using UnityEngine;

namespace Framework.Editor
{
    public class EndTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            ListPool<string>.Clear();
            StringEvaluator.ClearCache();
            context.Clear();
            Resources.UnloadUnusedAssets();
        }
    }
}