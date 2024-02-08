using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Framework.GameplayTags.Editor
{
    public class GameplayTagAssetView : EditorWindow
    {
        private GameplayTagAsset asset;

        [SerializeField]
        private TreeViewState treeViewState;

        private static readonly Vector2 defaultSize = new Vector2(300, 200);
        
        public GameplayTagAssetTreeView assetView
        {
            get;
            private set;
        }

        public static GameplayTagAssetView Open(Rect position, bool showSelect = false, bool multiSelect = false, bool showSearch = false)
        {
            var view = GetWindow<GameplayTagAssetView>();
            view.position = new Rect(position.position, Vector2.zero);
            view.ShowAsDropDown(position, defaultSize);
            view.assetView.ExpandAll();

            view.assetView.showSelect = showSelect;
            view.assetView.multiSelect = multiSelect;
            view.assetView.showSearch = showSearch;

            return view;
        }
        
        private void OnEnable()
        {
            asset = GameplayTagAsset.defaultForEditor;
            if (treeViewState == null)
            {
                treeViewState = new TreeViewState();
            }

            assetView = new GameplayTagAssetTreeView(asset, treeViewState);
        }

        private void OnGUI()
        {
            var height = position.height;

            var rectHeight = height - 25;
            var rect = EditorGUILayout.GetControlRect(true, rectHeight);
            assetView.OnGUI(rect);

            rect.y += rectHeight;
            rect.height = 18;
            rect.width *= 0.333f;
            if (GUI.Button(rect, "Expand All"))
            {
                assetView.ExpandAll();
            }

            rect.x += rect.width;
            if (GUI.Button(rect, "Collapse All"))
            {
                assetView.CollapseAll();
            }
            
            rect.x += rect.width;
            if (GUI.Button(rect, "Edit Tag"))
            {
                Selection.activeObject = asset;
                Close();
            }
        }
        
        private void OnLostFocus()
        {
            Close();
        }

        public void SetFilter(string filter)
        {
            assetView.filter = filter;
        }
        
        public void SetSelections(IEnumerable<string> selection)
        {
            assetView.SetSelections(selection);
        }
    }
}