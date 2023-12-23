using Framework.Core;
using UnityEditor.SceneManagement;

namespace Framework.Editor
{
    public class PrepareTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            EditorSceneManager.SaveOpenScenes();
            
            if (context.buildParameters.force)
            {
                IOUtility.ClearDirectory(context.buildPipelinePath);
            }
            
            context.Start();
        }
    }
}