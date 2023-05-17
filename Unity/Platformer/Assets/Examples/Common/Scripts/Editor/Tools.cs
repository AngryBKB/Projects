using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Platformer.Example
{
    public class Tools
    {
        private const string scenePath = "Assets/Examples/Menu/Scene.unity";
        
        private const string assetsPath = "Assets";

        [MenuItem("Tools/统计代码行数")]
        private static void Clac()
        {
            if (!Directory.Exists(assetsPath))
            {
                return;
            }

            var fileName = Directory.GetFiles(assetsPath, "*.cs", SearchOption.AllDirectories);
            var totalLine = 0;
            foreach (var file in fileName)
            {
                if (file.Contains("ThirdPlugins"))
                {
                    continue;
                }
                
                var line = 0;
                var sr = new StreamReader(file);
                while (sr.ReadLine() != null)
                {
                    line += 1;
                }

                totalLine += line;
            }
            
            Debug.LogError($"total:{totalLine}");
        }

        [MenuItem("Tools/Start From Menu")]
        private static void OpenMenu()
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.isDirty)
            {
                var i = EditorUtility.DisplayDialogComplex("Scene(s) Have Been Modified", $"Do you want to save the changes you made in the scenes:\n{scene.path}\n\n Your changes will be lost if you don't save them", "Save", "Cancel", "Don't Save");
                if (i == 1)
                {
                    return;
                }
                
                if (i == 0)
                {
                    EditorSceneManager.SaveScene(scene);
                }
            }
            
            EditorSceneManager.OpenScene(scenePath);
            EditorApplication.isPlaying = true;
        }

        [MenuItem("Tools/Open persistentDataPath")]
        private static void OpenPersistentDataPath()
        {
            Application.OpenURL(Application.persistentDataPath);
        }
    }
}