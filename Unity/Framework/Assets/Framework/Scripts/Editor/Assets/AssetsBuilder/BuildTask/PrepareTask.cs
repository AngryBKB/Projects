using Framework.Core;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace Framework.Editor
{
    public class PrepareTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.isDirty)
            {
                EditorSceneManager.SaveScene(scene);
            }
            
            if (context.buildParameters.force)
            {
                IOUtility.ClearDirectory(context.buildPipelinePath);
            }
            
            context.Start();
        }
    }
}