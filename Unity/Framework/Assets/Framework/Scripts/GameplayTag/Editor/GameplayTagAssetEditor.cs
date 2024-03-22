using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Framework.GameplayTags.Editor
{
    [CustomEditor(typeof(GameplayTagAsset))]
    public class GameplayTagAssetEditor : UnityEditor.Editor
    {
        private GameplayTagAsset asset;
        private string newTag = "X.Y.Z";

        [SerializeField]
        private TreeViewState treeViewState;
        private GameplayTagAssetTreeView view;
        
        private void OnEnable()
        {
            asset = target as GameplayTagAsset;
            if (treeViewState == null)
            {
                treeViewState = new TreeViewState();
            }

            view = new GameplayTagAssetTreeView(asset, treeViewState);
            view.onPopMenuAction += OnPopMenuAction;
        }

        private void OnPopMenuAction(int i, string tag, Rect rect)
        {
            if (i == 0)
            {
                newTag = tag + ".";
            }
            else
            {
                view.DefaultOnPopMenuAction(i, tag, rect);
            }
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            var rect = EditorGUILayout.GetControlRect(true, 700);
            view.OnGUI(rect);

            if (view.showSearch || view.showSelect)
            {
                rect.y += EditorStyles.toolbarSearchField.fixedHeight;
            }
            
            var count = view.GetRows().Count;
            rect.y += Mathf.Min((Mathf.Max(count, 1) + 1) * 16, 700);
            rect.height = 18;

            newTag = GUI.TextField(new Rect(rect.x, rect.y, rect.width * 0.5f, rect.height), newTag);

            if (GUI.Button(new Rect(rect.x + rect.width * 0.5f, rect.y, rect.width * 0.5f, rect.height), "Add"))
            {
                if (asset.AddTagForEditor(newTag))
                {
                    EditorUtility.SetDirty(asset);
                    view.Reload();
                }
            }
            
            rect.y += rect.height;
            if (GUI.Button(new Rect(rect.x, rect.y, rect.width * 0.5f, rect.height), "Expand All"))
            {
                view.ExpandAll();
            }

            if (GUI.Button(new Rect(rect.x + rect.width * 0.5f, rect.y, rect.width * 0.5f, rect.height), "Collapse All"))
            {
                view.CollapseAll();
            }

            rect.y += rect.height;
            if (GUI.Button(rect, "Reload"))
            {
                GameplayTagsManager.Instance.Init(asset);
                view.Reload();
            }
  
            serializedObject.ApplyModifiedProperties();
        }

        private void OnDisable()
        {
            view.onPopMenuAction -= OnPopMenuAction;

            if (EditorUtility.IsDirty(asset))
            {
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                GameplayTagsManager.Instance.Init(asset);
            }
        }
    }
}