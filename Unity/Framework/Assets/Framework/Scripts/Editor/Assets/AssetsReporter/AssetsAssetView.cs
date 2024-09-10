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
    public class AssetsAssetView
    {
        private AssetsReporter reporter;

        [SerializeField]
        private TreeViewState assetTreeViewState;

        private AssetTreeView assetTreeView;

        [SerializeField]
        private TreeViewState bundleTreeViewState;

        private BundleTreeView bundleTreeView;

        private float splitterPos;
        private Rect splitterRect;
        private bool dragging;
        private const float SplitterHeight = 3;
        private Vector2 position1;
        private Vector2 position2;

        public void OnEnable()
        {
            assetTreeViewState = new TreeViewState();
            assetTreeView = new AssetTreeView(assetTreeViewState, AssetTreeView.GetMultiColumnHeader());

            bundleTreeViewState = new TreeViewState();
            bundleTreeView = new BundleTreeView(bundleTreeViewState, BundleTreeView.GetMultiColumnHeader());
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
            assetTreeView.OnGUI(new Rect(0, rect.yMin, rect.width, splitterPos - rect.yMin));
            GUILayout.EndScrollView();

            GUILayout.Box("", GUILayout.Height(SplitterHeight), GUILayout.MaxHeight(SplitterHeight), GUILayout.MinHeight(SplitterHeight), GUILayout.ExpandWidth(true));
            splitterRect = GUILayoutUtility.GetLastRect();
            EditorGUIUtility.AddCursorRect(splitterRect, MouseCursor.ResizeVertical);

            position2 = GUILayout.BeginScrollView(position2, GUILayout.ExpandHeight(true));

            AssetManifest manifest = default;
            if (reporter != null)
            {
                var selects = assetTreeView.GetSelection();
                if (selects.Count > 0)
                {
                    var select = selects[0];
                    var items = assetTreeView.GetRows();
                    foreach (var item in items)
                    {
                        if (item.id == select)
                        {
                            manifest = ((AssetTreeView.AssetTreeViewItem)item).manifest;
                            break;
                        }
                    }
                }
            }

            bundleTreeView.SetAssetManifest(manifest);
            bundleTreeView.OnGUI(new Rect(0, 0, rect.width, rect.height - splitterPos));
            GUILayout.EndScrollView();

            GUILayout.EndVertical();

            if (Event.current != null && window != null)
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

        public void SetReporter(AssetsReporter value)
        {
            reporter = value;
            assetTreeView.SetReporter(value);
            bundleTreeView.SetReporter(value);
        }

        public class AssetTreeView : TreeView
        {
            private AssetsReporter reporter;

            public AssetTreeView(TreeViewState state, MultiColumnHeader multiColumnHeader) : base(state, multiColumnHeader)
            {
                Reload();

                multiColumnHeader.sortingChanged += OnSortingChanged;
            }

            private void OnSortingChanged(MultiColumnHeader mch)
            {
                SortChildren(rootItem);
                Reload();
            }

            private void SortChildren(TreeViewItem root)
            {
                if (!root.hasChildren)
                {
                    return;
                }

                var items = root.children;
                var sortedColumns = multiColumnHeader.state.sortedColumns;
                if (sortedColumns.Length == 0)
                {
                    return;
                }

                if (sortedColumns[0] == 0)
                {
                    bool ascending = multiColumnHeader.IsSortedAscending(sortedColumns[0]);
                    items.Sort((a, b) =>
                    {
                        var a1 = (AssetTreeViewItem)a;
                        var b1 = (AssetTreeViewItem)b;

                        return ascending ? string.Compare(a1.manifest.assetName, b1.manifest.assetName, StringComparison.Ordinal) : string.Compare(b1.manifest.assetName, a1.manifest.assetName, StringComparison.Ordinal);
                    });
                }
            }

            protected override TreeViewItem BuildRoot()
            {
                var root = new AssetTreeViewItem { id = 0, depth = -1, displayName = "Root" };
                var items = new List<TreeViewItem>();
                if (reporter != null)
                {
                    var assetManifests = reporter.assetsManifest.GetAssetManifests();
                    var id = 1;
                    foreach (var manifest in assetManifests.Values)
                    {
                        var item = new AssetTreeViewItem
                        {
                            id = id,
                            manifest = manifest,
                        };

                        items.Add(item);
                        id += 1;
                    }
                }

                SetupParentsAndChildrenFromDepths(root, items);
                return root;
            }

            protected override IList<TreeViewItem> BuildRows(TreeViewItem root)
            {
                SortChildren(root);
                return base.BuildRows(root);
            }

            protected override void RowGUI(RowGUIArgs args)
            {
                for (var i = 0; i < args.GetNumVisibleColumns(); ++i)
                {
                    CellGUI(args.GetCellRect(i), ((AssetTreeViewItem)args.item).manifest, args.GetColumn(i));
                }
            }

            private void CellGUI(Rect cellRect, AssetManifest manifest, int column)
            {
                CenterRectUsingSingleLineHeight(ref cellRect);
                if (column == 0)
                {
                    EditorGUI.LabelField(cellRect, manifest.assetName);
                }
                else if (column == 1)
                {
                    if (reporter.assetsManifest.TryGetValue(manifest.bundleIDs[0], out var bundleManifest))
                    {
                        EditorGUI.LabelField(cellRect, bundleManifest.bundleName);
                    }
                }
            }

            public void SetReporter(AssetsReporter value)
            {
                reporter = value;
                Reload();
            }

            public static MultiColumnHeader GetMultiColumnHeader()
            {
                var columns = new[]
                {
                    new MultiColumnHeaderState.Column(),
                    new MultiColumnHeaderState.Column(),
                };

                var column = columns[0];
                column.headerContent = new GUIContent("Asset Path");
                column.minWidth = 100;
                column.width = 560;
                column.maxWidth = 10000;
                column.headerTextAlignment = TextAlignment.Left;
                column.canSort = true;
                column.autoResize = true;

                column = columns[1];
                column.headerContent = new GUIContent("Main Bundle");
                column.minWidth = 100;
                column.width = 150;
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

        public class BundleTreeView : TreeView
        {
            private AssetsReporter reporter;
            private AssetManifest manifest;

            public BundleTreeView(TreeViewState state, MultiColumnHeader multiColumnHeader) : base(state, multiColumnHeader)
            {
                Reload();
            }

            protected override TreeViewItem BuildRoot()
            {
                var root = new BundleTreeViewItem { id = 0, depth = -1, displayName = "Root" };
                var items = new List<TreeViewItem>();
                if (reporter != null && !string.IsNullOrEmpty(manifest.assetName))
                {
                    var id = 1;
                    foreach (var bundleID in manifest.bundleIDs)
                    {
                        var item = new BundleTreeViewItem
                        {
                            id = id,
                        };

                        reporter.assetsManifest.TryGetValue(bundleID, out item.manifest);

                        items.Add(item);
                        id += 1;
                    }
                }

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
                Reload();
            }

            public void SetAssetManifest(AssetManifest value)
            {
                manifest = value;
                Reload();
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
                column.headerContent = new GUIContent("Depend Bundles");
                column.minWidth = 100;
                column.width = 360;
                column.maxWidth = 10000;
                column.headerTextAlignment = TextAlignment.Left;
                column.canSort = false;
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
    }
}