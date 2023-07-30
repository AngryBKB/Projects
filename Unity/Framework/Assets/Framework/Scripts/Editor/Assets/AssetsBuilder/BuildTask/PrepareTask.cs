using Framework.Core;

namespace Framework.Editor
{
    public class PrepareTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            StringEvaluator.ClearCache();
        }
    }
}