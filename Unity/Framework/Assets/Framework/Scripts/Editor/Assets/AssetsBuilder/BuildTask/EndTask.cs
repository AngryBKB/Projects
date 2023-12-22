using Framework.Core;
using Framework.Utils;
using UnityEngine;

namespace Framework.Editor
{
    public class EndTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            ListPool<string>.Clear();
            StringEvaluator.ClearCache();
            Resources.UnloadUnusedAssets();
        }
    }
}