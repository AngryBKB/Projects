using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Framework.Editor
{
    public class SceneWindow : EditorWindow
    {
        private Vector2 scrPos;

        private readonly string[] buildSceneFolders = new  string[] {"Assets/Scenes"};
        private readonly string[] contentSceneFolders = new string[] {"Assets/Contents/Scenes"};

        private string[] buildSceneGuids;
        private string[] contentSceneGuids;
        
        [MenuItem("Tools/Scene/Scene Window", priority = 9)]
        public static void Open()
        {
            var window = GetWindow(typeof(SceneWindow));
            window.titleContent = new GUIContent("Scene Window");
            window.Show();
        }

        private void OnEnable()
        {
            buildSceneGuids = AssetDatabase.FindAssets("t:Scene", buildSceneFolders);
            contentSceneGuids = AssetDatabase.FindAssets("t:Scene", contentSceneFolders);
        }

        private void OnGUI()
        {
            scrPos = GUILayout.BeginScrollView(scrPos, GUILayout.Width(position.width), GUILayout.Height(position.height));

            if (buildSceneGuids != null)
            {
                foreach (var scene in buildSceneGuids)
                {
                    var path = AssetDatabase.GUIDToAssetPath(scene);
                    if (GUILayout.Button(path))
                    {
                        EditorApplication.delayCall += () =>  OpenScene(path);
                    }
                }
            }
            
            EditorGUILayout.Space(20);
            
            if (contentSceneGuids != null)
            {
                foreach (var scene in contentSceneGuids)
                {
                    var path = AssetDatabase.GUIDToAssetPath(scene);
                    if (GUILayout.Button(path))
                    {
                        EditorApplication.delayCall += () =>  OpenScene(path);
                    }
                }
            }
            
            GUILayout.EndScrollView();
        }
        
        private static void OpenScene(string path)
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            }
        }
    }
}