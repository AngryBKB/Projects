using UnityEditor;
using UnityEngine;

namespace Examples.Editor.QuadTree
{
    public class QuadTreeWindow : EditorWindow
    {
        private string assetPath = "Assets/Contents/ScriptableAssets/QuadTreeData.asset";
        
        [MenuItem("Tools/QuadTree", priority = 6)]
        public static void OpenWindow()
        {
            var window = GetWindow<QuadTreeWindow>();
            window.titleContent = new GUIContent("QuadTree Window");
            window.minSize = new Vector2(430, 250);
            window.Show();
        }
        private void OnGUI()
        {
            if (Application.isPlaying)
            {
                return;
            }

            assetPath = GUILayout.TextField(assetPath);
            
            if (GUILayout.Button("Save"))
            {
                var quadTreeData = AssetDatabase.LoadAssetAtPath<QuadTreeData>(assetPath);
                if (quadTreeData == null)
                {
                    quadTreeData = CreateInstance<QuadTreeData>();
                    AssetDatabase.CreateAsset(quadTreeData, assetPath);
                }

                var root = FindObjectOfType<QuadTreeCreator>();
                var transform = root.transform;

                quadTreeData.bounds2D = new Bounds2D(transform.position, root.size);
                quadTreeData.nodeDatas.Clear();
                
                var childCount = transform.childCount;
                for (var i = 0; i < childCount; i++)
                {
                    var child = transform.GetChild(i);
                    var nodeData = new NodeData();

                    nodeData.assetPath = "Prefabs/NodePrefab.prefab";
                    nodeData.bounds = new Bounds2D(child.position, new Vector2(5, 5));
                    quadTreeData.nodeDatas.Add(nodeData);
                }

                EditorUtility.SetDirty(quadTreeData);
                AssetDatabase.SaveAssetIfDirty(quadTreeData);
                AssetDatabase.Refresh();
            }
        }
    }
}