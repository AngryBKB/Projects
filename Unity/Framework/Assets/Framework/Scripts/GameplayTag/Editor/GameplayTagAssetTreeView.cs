using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Framework.GameplayTags.Editor
{
    public class GameplayTagAssetTreeView : TreeView
    {
        private readonly GameplayTagAsset asset;
        private readonly HashSet<string> selectItems = new HashSet<string>(8);
        private readonly SearchField searchField;

        public bool showSelect = false;
        public bool multiSelect = false;
        public bool showSearch = true;
        public bool showAction = true;
        public string filter;

        public event Action<int, string, Rect> onPopMenuAction;
        public event Action<IEnumerable<string>> onConfirmSelection;

        public GameplayTagAssetTreeView(GameplayTagAsset asset, TreeViewState state) : base(state)
        {
            this.asset = asset;
            searchField = new SearchField();
            searchField.downOrUpArrowKeyPressed += SetFocusAndEnsureSelectedItem;

            Reload();
        }

        public override void OnGUI(Rect rect)
        {
            ToolbarGUI(ref rect);
            base.OnGUI(rect);
        }
        
        private void ToolbarGUI(ref Rect cellRect)
        {
            EditorGUILayout.BeginHorizontal();
            var rect = cellRect;
            rect.height = 16;
            
            if (showSearch)
            {
                if (showSelect)
                {
                    rect.width -= 40;
                }
                
                searchString = searchField.OnToolbarGUI(rect, searchString);
                rect.x += rect.width;
            }

            if (showSelect)
            {
                var style = new GUIStyle(EditorStyles.iconButton);
                style.normal.textColor = Color.green;
                style.active.textColor = Color.green;
                style.onHover.textColor = Color.green;

                rect.x += 8;
                rect.width = 32;
                if (GUI.Button(rect, "√", style))
                {
                    onConfirmSelection?.Invoke(selectItems);
                }
            }

            if (showSelect || showSearch)
            {
                cellRect.y += rect.height;
                cellRect.height -= EditorStyles.toolbarSearchField.fixedHeight;
            }
            
            EditorGUILayout.EndHorizontal();
        }

        protected override TreeViewItem BuildRoot()
        {
            var root = new TreeViewItem { id = 0, depth = -1, displayName = "Root" };
            return root;
        }

        protected override IList<TreeViewItem> BuildRows(TreeViewItem root)
        {
            //这里基于root节点建立树
            //清空原来的行
            var rows = GetRows();
            if (rows == null)
            {
                rows = new List<TreeViewItem>();
            }
            else
            {
                rows.Clear();
            }

            var id = 1;
            const int depth = 0;
            var allItems = new Dictionary<string, GameplayTagTreeViewItem>();

            //建立所有的行
            var tags = asset.tags;
            var isSearch = showSearch && hasSearch;
            var hasFilter = !string.IsNullOrEmpty(filter);
            foreach (var tag in tags)
            {
                var ts = tag.Split('.');
                var count = ts.Length;
                if (count == 0)
                {
                    continue;
                }

                var d = depth;
                var last = "";
                for (int i = 0; i < count; i++)
                {
                    var t = ts[i];
                    last = i == 0 ? t : string.Format("{0}.{1}", last, t);

                    if (allItems.TryGetValue(last, out var item))
                    {
                        if (!isSearch)
                        {
                            d = item.depth + 1;
                        }

                        continue;
                    }

                    var canSelect = true;
                    if (hasFilter)
                    {
                        var tc = CheckFilter(last);
                        if (tc < 0)
                        {
                            continue;
                        }

                        canSelect = tc > 0;
                    }

                    item = new GameplayTagTreeViewItem() { tag = last, canSelect = canSelect, id = id++, depth = d };
                    if (isSearch)
                    {
                        item.displayName = last;
                    }
                    else
                    {
                        d += 1;
                        item.displayName = t;
                    }

                    allItems.Add(item.tag, item);
                }
            }

            // 用于初始化所有项的 TreeViewItem.children 和 .parent 的实用方法。
            foreach (var item in allItems.Values)
            {
                rows.Add(item);
            }
            
            //根据父子关系建立深度
            SetupParentsAndChildrenFromDepths(root, rows);
            return base.BuildRows(root);
        }

        private int CheckFilter(string tag)
        {
            if (string.Equals(tag, filter, StringComparison.CurrentCulture))
            {
                return 1;
            }

            if (filter.Length > tag.Length && filter[tag.Length] == '.' && filter.StartsWith(tag, StringComparison.CurrentCulture))
            {
                return 0;
            }

            if (tag.Length > filter.Length && tag[filter.Length] == '.' && tag.StartsWith(filter, StringComparison.CurrentCulture))
            {
                return 2;
            }

            return -1;
        }

        protected override void RowGUI(RowGUIArgs args)
        {
            CellGUI(args.rowRect, (GameplayTagTreeViewItem)args.item);
        }

        private void CellGUI(Rect cellRect, GameplayTagTreeViewItem item)
        {
            CenterRectUsingSingleLineHeight(ref cellRect);
            var rowCellRect = cellRect;
            
            cellRect.x += 16 * (item.depth + 1);
            if (showSelect)
            {
                if (item.canSelect)
                {
                    var tag = item.tag;
                    var isSelect = selectItems.Contains(tag);
                    EditorGUI.BeginChangeCheck();
                    var toggleRect = cellRect;
                    toggleRect.width = 16;
                    isSelect = EditorGUI.Toggle(toggleRect, isSelect, EditorStyles.toggle);
                    if (EditorGUI.EndChangeCheck())
                    {
                        if (!multiSelect)
                        {
                            selectItems.Clear();
                        }
                    
                        if (isSelect)
                        {
                            selectItems.Add(tag);
                        }
                        else
                        {
                            selectItems.Remove(tag);
                        }
                    }
                }
          
                cellRect.x += 16;
            }
                
            GUI.Label(cellRect, item.displayName);

            if (showAction)
            {
                var rect = rowCellRect;
                rect.x += rect.width - 16;
                rect.width = 16;
                if (GUI.Button(rect, "", EditorStyles.foldoutHeaderIcon))
                {
                    var menu = new GenericMenu();
                    menu.AddItem(new GUIContent("Add"), false, obj => onPopMenuAction?.Invoke(0, obj as string, rect), item.tag);
                    menu.AddItem(new GUIContent("Rename"), false, obj => onPopMenuAction?.Invoke(1, obj as string, rect), item.tag);
                    menu.AddItem(new GUIContent("Delete"), false, obj => onPopMenuAction?.Invoke(2, obj as string, rect), item.tag);
                    menu.ShowAsContext();
                }
            }
        }

        public void SetSelections(IEnumerable<string> selections)
        {
            if (selections == null)
            {
                return;
            }
            
            var hasFilter = !string.IsNullOrEmpty(filter);
            foreach (var selection in selections)
            {
                if (hasFilter && CheckFilter(selection) < 1)
                {
                    continue;
                }
                
                if (GameplayTagsManager.Instance.CheckIsValid(selection))
                {
                    selectItems.Add(selection);
                }
            }

            Reload();
        }
        
        public void DefaultOnPopMenuAction(int i, string tag, Rect rect)
        {
            if (i == 0)
            {
                
            }
            else if (i == 1)
            {
                var window = EditorWindow.GetWindow<GameplayTagRenameWindow>();
                var btnRect = new Rect(rect.xMin, rect.yMin + 120, 0, 0);
                btnRect.position = GUIUtility.GUIToScreenPoint(btnRect.position);
                window.ShowAsDropDown(btnRect, new Vector2(200, 120));

                window.Setup(tag);
                window.onRename += newName =>
                {
                    if (asset.RenameTagForEditor(tag, newName))
                    {
                        EditorUtility.SetDirty(asset);
                        Reload();
                    }
                            
                    window.Close();
                };
            }
            else if (i == 2)
            {
                if (asset.RemoveTagForEditor(tag))
                {
                    EditorUtility.SetDirty(asset);
                    Reload();
                }
            }
        }
    }

    public class GameplayTagTreeViewItem : TreeViewItem
    {
        public string tag;
        public bool canSelect;
    }
    
    public class GameplayTagRenameWindow : EditorWindow
    {
        private string tag;
        private string oldName;
        private string newName;
        public event Action<string> onRename;

        public GameplayTagRenameWindow()
        {
            titleContent = new GUIContent(nameof(GameplayTagRenameWindow));
        }

        public void Setup(string t)
        {
            var index = t.LastIndexOf('.');
            if (index >= 0)
            {
                tag = t.Substring(0, index);
                oldName = t.Substring(index + 1);
            }
            else
            {
                oldName = t;
            }
        }
        
        protected void OnGUI()
        {
            GUILayout.Label(oldName);
            newName = GUILayout.TextField(newName);
            if (GUILayout.Button("Rename"))
            {
                if (!string.IsNullOrWhiteSpace(newName) && newName.Length > 0 && newName != oldName)
                {
                    string tagName;
                    if (string.IsNullOrEmpty(tag))
                    {
                        tagName = newName;
                    }
                    else
                    {
                        tagName = string.Format("{0}.{1}", tag, newName);
                    }

                    onRename?.Invoke(tagName);
                }
            }
        }

        private void OnLostFocus()
        {
            Close();
        }
    }
}