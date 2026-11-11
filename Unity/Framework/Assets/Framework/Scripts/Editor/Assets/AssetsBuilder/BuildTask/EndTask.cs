using Framework.Core;
using Framework.Pool;
using UnityEngine;

namespace Framework.Editor
{
    public class EndTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            context.Clear();
            StringEvaluator.ClearCache();
            ListPool.Clear();
            HashSetPool.Clear();
            Resources.UnloadUnusedAssets();
        }
    }
}