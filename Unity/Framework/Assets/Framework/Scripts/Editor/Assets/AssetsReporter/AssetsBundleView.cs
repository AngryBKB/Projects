using System;
using System.Collections.Generic;
using Framework.Core;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using EventType = UnityEngine.EventType;

namespace Framework.Editor
{
    [Serializable]
    public class AssetsBundleView
    {
        private AssetsReporter reporter;

        [SerializeField]
        private TreeViewState bundleTreeViewState;

        private BundleTreeView bundleTreeView;

        [SerializeField]
        private TreeViewState assetTreeViewState;

        private AssetTreeView assetTreeView;

        private float splitterPos;
        private Rect splitterRect;
        private bool dragging;
        private const float SplitterHeight = 3;
        private Vector2 position1;
        private Vector2 position2;
        private BundleTreeView.BundleTreeViewItem selectedItem;

        public void OnEnable()
        {
            bundleTreeViewState = new TreeViewState();
            bundleTreeView = new BundleTreeView(bundleTreeViewState, BundleTreeView.GetMultiColumnHeader());

            assetTreeViewState = new TreeViewState();
            assetTreeView = new AssetTreeView(assetTreeViewState, AssetTreeView.GetMultiColumnHeader());
        }

        public void SetReporter(AssetsReporter value)
        {
            reporter = value;
            assetTreeView.SetReporter(value);
            bundleTreeView.SetReporter(value);
        }
        
        public void OnGUI(EditorWindow window, Rect rect)
        {
            if (splitterPos == 0)
            {
                splitterPos = rect.height * 0.666f;
            }

            splitterPos = Mathf.Clamp(splitterPos, rect.height * 0.2f, rect.height * 0.8f);

            GUILayout.BeginVertical();

            position1 = GUILayout.BeginScrollView(position1, GUILayout.Height(splitterPos), GUILayout.MaxHeight(splitterPos), GUILayout.MinHeight(splitterPos));
            bundleTreeView.OnGUI(new Rect(0, rect.yMin, rect.width, splitterPos - rect.yMin));
            GUILayout.EndScrollView();

            GUILayout.Box("", GUILayout.Height(SplitterHeight), GUILayout.MaxHeight(SplitterHeight), GUILayout.MinHeight(SplitterHeight), GUILayout.ExpandWidth(true));
            splitterRect = GUILayoutUtility.GetLastRect();
            EditorGUIUtility.AddCursorRect(splitterRect, MouseCursor.ResizeVertical);

            position2 = GUILayout.BeginScrollView(position2, GUILayout.ExpandHeight(true));

            BundleTreeView.BundleTreeViewItem tempItem = null;
            if (reporter != null)
            {
                var selects = bundleTreeView.GetSelection();
                if (selects.Count > 0)
                {
                    var select = selects[0];
                    if (selectedItem == null || selectedItem.id != select)
                    {
                        var items = bundleTreeView.GetRows();
                        foreach (var item in items)
                        {
                            if (item.id == select)
                            {
                                tempItem = (BundleTreeView.BundleTreeViewItem)item;
                                break;
                            }
                        }
                    }
                    else
                    {
                        tempItem = selectedItem;
                    }
                }
            }

            selectedItem = tempItem;
            
            BundleManifest manifest;
            if (selectedItem != null)
            {
                manifest = selectedItem.manifest;
            }
            else
            {
                manifest = new BundleManifest();
            }

            assetTreeView.SetBundleManifest(manifest);
            assetTreeView.OnGUI(new Rect(0, 0, rect.width, rect.height - splitterPos));
            GUILayout.EndScrollView();

            GUILayout.EndVertical();

            if (Event.current != null)
            {
                switch (Event.current.rawType)
                {
                    case EventType.MouseDown:
                        if (splitterRect.Contains(Event.current.mousePosition))
                        {
                            dragging = true;
                        }

                        break;
                    case EventType.MouseDrag:
                        if (dragging)
                        {
                            splitterPos += Event.current.delta.y;
                            window.Repaint();
                        }

                        break;
                    case EventType.MouseUp:
                        if (dragging)
                        {
                            dragging = false;
                        }

                        break;
                }
            }
        }

        public class BundleTreeView : TreeView
        {
            private readonly List<TreeViewItem> items = new List<TreeViewItem>();
            private AssetsReporter reporter;
            private bool reload;

            public BundleTreeView(TreeViewState state, MultiColumnHeader multiColumnHeader) : base(state, multiColumnHeader)
            {
                reload = true;
                multiColumnHeader.sortingChanged += OnSortingChanged;
            }

            private void OnSortingChanged(MultiColumnHeader mch)
            {
                reload = true;
            }

            private void SortChildren()
            {
                if (items.Count == 0)
                {
                    return;
                }

                var sortedColumns = multiColumnHeader.state.sortedColumns;
                if (sortedColumns.Length == 0)
                {
                    return;
                }

                var ascending = multiColumnHeader.IsSortedAscending(sortedColumns[0]);
                items.Sort((a, b) =>
                {
                    var a1 = (BundleTreeViewItem)a;
                    var b1 = (BundleTreeViewItem)b;

                    if (ascending)
                    {
                        return string.Compare(a1.manifest.bundleName, b1.manifest.bundleName, StringComparison.Ordinal);
                    }
                    
                    return string.Compare(b1.manifest.bundleName, a1.manifest.bundleName, StringComparison.Ordinal);
                });
            }

            public override void OnGUI(Rect rect)
            {
                if (reload)
                {
                    Reload();
                    reload = false;
                }
                
                base.OnGUI(rect);
            }

            protected override TreeViewItem BuildRoot()
            {
                items.Clear();
                if (reporter != null)
                {
                    var bundleManifests = reporter.assetsManifest.GetBundleManifests();
                    var id = 1;
                    foreach (var manifest in bundleManifests)
                    {
                        var item = new BundleTreeViewItem
                        {
                            id = id,
                            manifest = manifest,
                        };

                        items.Add(item);
                        id += 1;
                    }
                    
                    SortChildren();
                }

                var root = new BundleTreeViewItem { id = 0, depth = -1, displayName = "Root" };
                SetupParentsAndChildrenFromDepths(root, items);
                return root;
            }

            protected override void RowGUI(RowGUIArgs args)
            {
                for (var i = 0; i < args.GetNumVisibleColumns(); ++i)
                {
                    CellGUI(args.GetCellRect(i), ((BundleTreeViewItem)args.item).manifest, args.GetColumn(i));
                }
            }

            private void CellGUI(Rect cellRect, BundleManifest bundleManifest, int column)
            {
                CenterRectUsingSingleLineHeight(ref cellRect);
                if (column == 0)
                {
                    EditorGUI.LabelField(cellRect, bundleManifest.bundleName);
                }
                else if (column == 1)
                {
                    EditorGUI.LabelField(cellRect, GameUtility.GetDisplaySize(bundleManifest.size));
                }
                else if (column == 2)
                {
                    EditorGUI.LabelField(cellRect, bundleManifest.crc);
                }
                else if (column == 3)
                {
                    EditorGUI.LabelField(cellRect, bundleManifest.encryptionMethod.ToString());
                }
                else if (column == 4)
                {
                    if (bundleManifest.encryptionMethod != BundleEncryptionMethod.None)
                    {
                        EditorGUI.LabelField(cellRect, bundleManifest.encryptionKey.ToString());
                    }
                }
            }

            public void SetReporter(AssetsReporter value)
            {
                reporter = value;
                reload = true;
            }

            public static MultiColumnHeader GetMultiColumnHeader()
            {
                var columns = new[]
                {
                    new MultiColumnHeaderState.Column(),
                    new MultiColumnHeaderState.Column(),
                    new MultiColumnHeaderState.Column(),
                    new MultiColumnHeaderState.Column(),
                    new MultiColumnHeaderState.Column(),
                };

                var column = columns[0];
                column.headerContent = new GUIContent("Bundle Name");
                column.minWidth = 100;
                column.width = 360;
                column.maxWidth = 10000;
                column.headerTextAlignment = TextAlignment.Left;
                column.canSort = true;
                column.autoResize = true;

                column = columns[1];
                column.headerContent = new GUIContent("Size");
                column.minWidth = 100;
                column.width = 150;
                column.maxWidth = 10000;
                column.headerTextAlignment = TextAlignment.Left;
                column.canSort = false;
                column.autoResize = true;
                
                column = columns[2];
                column.headerContent = new GUIContent("Crc");
                column.minWidth = 100;
                column.width = 150;
                column.maxWidth = 10000;
                column.headerTextAlignment = TextAlignment.Left;
                column.canSort = false;
                column.autoResize = true;

                column = columns[3];
                column.headerContent = new GUIContent("Encryption");
                column.minWidth = 100;
                column.width = 150;
                column.maxWidth = 10000;
                column.headerTextAlignment = TextAlignment.Left;
                column.canSort = false;
                column.autoResize = true;

                column = columns[4];
                column.headerContent = new GUIContent("Key");
                column.minWidth = 100;
                column.width = 150;
                column.maxWidth = 10000;
                column.headerTextAlignment = TextAlignment.Left;
                column.canSort = false;
                column.autoResize = true;

                return new MultiColumnHeader(new MultiColumnHeaderState(columns));
            }

            public class BundleTreeViewItem : TreeViewItem
            {
                public BundleManifest manifest;
            }
        }

        [Serializable]
        public class AssetTreeView : TreeView
        {
            private readonly List<TreeViewItem> items = new List<TreeViewItem>();
            private AssetsReporter reporter;
            private BundleManifest manifest;
            private bool reload;

            public AssetTreeView(TreeViewState state, MultiColumnHeader multiColumnHeader) : base(state, multiColumnHeader)
            {
                reload = true;
            }

            public override void OnGUI(Rect rect)
            {
                if (reload)
                {
                    Reload();
                    reload = false;
                }
                
                base.OnGUI(rect);
            }

            protected override TreeViewItem BuildRoot()
            {
                items.Clear();
                if (reporter != null && !string.IsNullOrEmpty(manifest.bundleName))
                {
                    var assetManifests = reporter.assetsManifest.GetAssetManifests();
                    var id = 1;
                    foreach (var assetManifest in assetManifests.Values)
                    {
                        if (reporter.assetsManifest.TryGetValue(assetManifest.bundleIDs[0], out var bundleManifest) && bundleManifest.bundleName == manifest.bundleName)
                        {
                            var item = new AssetTreeViewItem
                            {
                                id = id,
                                manifest = assetManifest,
                            };

                            items.Add(item);
                            id += 1;
                        }
                    }
                }

                var root = new AssetTreeViewItem { id = 0, depth = -1, displayName = "Root" };
                SetupParentsAndChildrenFromDepths(root, items);
                return root;
            }

            protected override void RowGUI(RowGUIArgs args)
            {
                for (var i = 0; i < args.GetNumVisibleColumns(); ++i)
                {
                    CellGUI(args.GetCellRect(i), ((AssetTreeViewItem)args.item).manifest, args.GetColumn(i));
                }
            }

            private void CellGUI(Rect cellRect, AssetManifest assetManifest, int column)
            {
                CenterRectUsingSingleLineHeight(ref cellRect);
                if (column == 0)
                {
                    EditorGUI.LabelField(cellRect, assetManifest.assetName);
                }
            }

            public void SetBundleManifest(BundleManifest value)
            {
                if (manifest.bundleName == value.bundleName)
                {
                    return;
                }
                
                manifest = value;
                reload = true;
            }

            public void SetReporter(AssetsReporter value)
            {
                reporter = value;
                reload = true;
            }

            public static MultiColumnHeader GetMultiColumnHeader()
            {
                var columns = new[]
                {
                    new MultiColumnHeaderState.Column(),
                };

                var column = columns[0];
                column.headerContent = new GUIContent("Assets");
                column.minWidth = 100;
                column.width = 560;
                column.maxWidth = 10000;
                column.headerTextAlignment = TextAlignment.Left;
                column.canSort = false;
                column.autoResize = true;

                return new MultiColumnHeader(new MultiColumnHeaderState(columns));
            }

            public class AssetTreeViewItem : TreeViewItem
            {
                public AssetManifest manifest;
            }
        }
    }
}