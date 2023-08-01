using System.Collections.Generic;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Framework.Editor
{
    public class AssetsReporterTreeView : TreeView
    {
        private readonly AssetsReporter reporter;

        public AssetsReporterTreeView(AssetsReporter reporter, TreeViewState state, MultiColumnHeader multiColumnHeader) : base(state, multiColumnHeader)
        {
            this.reporter = reporter;
            Reload();
        }

        protected override TreeViewItem BuildRoot()
        {
            var root = new AssetsReporterTreeViewItem {id = 0, depth = -1, displayName = "Root"};
            var allItems = new List<TreeViewItem> 
            {
                new AssetsReporterTreeViewItem {id = 1, displayName = "Build Start Time", info = reporter.startTime.ToString()},
                new AssetsReporterTreeViewItem {id = 2, displayName = "Build Time", info = reporter.buildTime.ToString()},
                new AssetsReporterTreeViewItem {id = 3, displayName = "Build Target", info = reporter.buildTarget.ToString()},
                new AssetsReporterTreeViewItem {id = 4, displayName = "BundleNamingMethod", info = reporter.namingMethod.ToString()},
                new AssetsReporterTreeViewItem {id = 5, displayName = "BundleEncryptionMethod", info = reporter.encryptionMethod.ToString()},
                new AssetsReporterTreeViewItem {id = 6, displayName = "BundleEncryptionKey", info = reporter.encryptionKey.ToString()},
                new AssetsReporterTreeViewItem {id = 7, displayName = "AssetBundleOptions", info = reporter.bundleOptions.ToString()},
                new AssetsReporterTreeViewItem {id = 8, displayName = "Asset Count", info = reporter.assetsManifest.GetAssetManifests().Count.ToString()},
                new AssetsReporterTreeViewItem {id = 9, displayName = "Bundle Count", info = reporter.assetsManifest.GetBundleManifests().Count.ToString()},
            };
    
            SetupParentsAndChildrenFromDepths (root, allItems);
            return root;
        }

        public static MultiColumnHeader GetMultiColumnHeader()
        {
            return new MultiColumnHeader(new MultiColumnHeaderState(GetColumns()));
        }
        
        private static MultiColumnHeaderState.Column[] GetColumns()
        {
            var retVal = new[]
            {
                new MultiColumnHeaderState.Column(),
                new MultiColumnHeaderState.Column(),
            };

            int counter = 0;

            retVal[counter].headerContent = new GUIContent("Title");
            retVal[counter].minWidth = 100;
            retVal[counter].width = 260;
            retVal[counter].maxWidth = 10000;
            retVal[counter].headerTextAlignment = TextAlignment.Left;
            retVal[counter].canSort = true;
            retVal[counter].autoResize = true;
            counter++;

            retVal[counter].headerContent = new GUIContent("Param");
            retVal[counter].minWidth = 100;
            retVal[counter].width = 150;
            retVal[counter].maxWidth = 10000;
            retVal[counter].headerTextAlignment = TextAlignment.Left;
            retVal[counter].canSort = false;
            retVal[counter].autoResize = true;

            return retVal;
        }
    }

    public class AssetsReporterTreeViewItem : TreeViewItem
    {
        public string info;
    }
}