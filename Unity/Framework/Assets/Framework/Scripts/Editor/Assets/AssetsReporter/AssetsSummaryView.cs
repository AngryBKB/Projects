using System;
using System.Collections.Generic;
using Framework.Core;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Framework.Editor
{
    [Serializable]
    public class AssetsSummaryView
    {
        private SummaryTreeView treeView;

        [SerializeField]
        private TreeViewState treeViewState;

        public void OnEnable()
        {
            treeViewState = new TreeViewState();
            treeView = new SummaryTreeView(treeViewState, SummaryTreeView.GetMultiColumnHeader());
        }

        public void SetReporter(AssetsReporter value)
        {
            treeView.SetReporter(value);
        }
        
        public void OnGUI(Rect rect)
        {
            treeView.OnGUI(rect);
        }

        public class SummaryTreeView : TreeView
        {
            private readonly List<TreeViewItem> items = new List<TreeViewItem>();
            private AssetsReporter reporter;
            private bool reload;

            public SummaryTreeView(TreeViewState state, MultiColumnHeader multiColumnHeader) : base(state, multiColumnHeader)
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
                if (reporter != null)
                {
                    items.Add(new SummaryTreeViewItem { id = 1, displayName = "Build Start Time", info = reporter.GetStartTime() });
                    items.Add(new SummaryTreeViewItem { id = 2, displayName = "Build Time", info = reporter.GetBuildTime() });
                    items.Add(new SummaryTreeViewItem { id = 3, displayName = "Build Target", info = reporter.buildTarget.ToString() });
                    items.Add(new SummaryTreeViewItem { id = 4, displayName = "BundleNamingMethod", info = reporter.namingMethod.ToString() });

                    var encryptionMethod = reporter.encryptionMethod;
                    items.Add(new SummaryTreeViewItem { id = 5, displayName = "BundleEncryptionMethod", info = encryptionMethod.ToString() });
                    if (encryptionMethod != BundleEncryptionMethod.None)
                    {
                        items.Add(new SummaryTreeViewItem { id = 6, displayName = "BundleEncryptionKey", info = reporter.encryptionKey.ToString() });
                    }
                    
                    items.Add(new SummaryTreeViewItem { id = 7, displayName = "CompressMethod", info = reporter.compressMethod.ToString() });
                    items.Add(new SummaryTreeViewItem { id = 9, displayName = "", info = "" });
                    items.Add(new SummaryTreeViewItem { id = 10, displayName = "Version", info = reporter.assetsManifest.GetVersion() });
                    items.Add(new SummaryTreeViewItem { id = 11, displayName = "Download Url", info = reporter.assetsManifest.GetDownloadUrl() });
                    items.Add(new SummaryTreeViewItem { id = 12, displayName = "Load Path", info = reporter.assetsManifest.GetLoadPath() });
                    items.Add(new SummaryTreeViewItem { id = 13, displayName = "Download Path", info = reporter.assetsManifest.GetDownloadPath() });
                    items.Add(new SummaryTreeViewItem { id = 14, displayName = "Download Temp Path", info = reporter.assetsManifest.GetDownloadTempPath() });
                    items.Add(new SummaryTreeViewItem { id = 15, displayName = "Asset Count", info = reporter.assetsManifest.GetAssetManifests().Count.ToString() });
                    items.Add(new SummaryTreeViewItem { id = 16, displayName = "Bundle Count", info = reporter.assetsManifest.GetBundleManifests().Count.ToString() });
                }

                var root = new SummaryTreeViewItem { id = 0, depth = -1, displayName = "Root" };
                SetupParentsAndChildrenFromDepths(root, items);
                return root;
            }

            protected override void RowGUI(RowGUIArgs args)
            {
                for (var i = 0; i < args.GetNumVisibleColumns(); ++i)
                {
                    CellGUI(args.GetCellRect(i), args.item as SummaryTreeViewItem, args.GetColumn(i));
                }
            }

            private void CellGUI(Rect cellRect, SummaryTreeViewItem item, int column)
            {
                CenterRectUsingSingleLineHeight(ref cellRect);
                if (column == 0)
                {
                    EditorGUI.LabelField(cellRect, item.displayName);
                }
                else if (column == 1)
                {
                    EditorGUI.LabelField(cellRect, item.info);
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
                };

                var column = columns[0];
                column.headerContent = new GUIContent("Title");
                column.minWidth = 100;
                column.width = 260;
                column.maxWidth = 10000;
                column.headerTextAlignment = TextAlignment.Left;
                column.canSort = false;
                column.autoResize = true;

                column = columns[1];
                column.headerContent = new GUIContent("Param");
                column.minWidth = 100;
                column.width = 150;
                column.maxWidth = 10000;
                column.headerTextAlignment = TextAlignment.Left;
                column.canSort = false;
                column.autoResize = true;
                
                return new MultiColumnHeader(new MultiColumnHeaderState(columns));
            }

            public class SummaryTreeViewItem : TreeViewItem
            {
                public string info;
            }
        }
    }
}