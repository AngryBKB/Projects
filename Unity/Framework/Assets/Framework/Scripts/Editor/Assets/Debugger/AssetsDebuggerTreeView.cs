using System.Collections.Generic;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Framework.Editor
{
    public class AssetsDebuggerTreeView : TreeView
    {
        private bool b;
        public AssetsDebuggerTreeView(TreeViewState state) : base(state)
        {
            b = false;
            Reload();
        }

        public AssetsDebuggerTreeView(TreeViewState state, MultiColumnHeaderState multiColumnHeader) : base(state, new MultiColumnHeader(multiColumnHeader))
        {
            b = true;
            rowHeight = 20;
            columnIndexForTreeFoldouts = 2;
            showAlternatingRowBackgrounds = true;
            showBorder = true;
            Reload();
        }

        protected override TreeViewItem BuildRoot()
        {
            // BuildRoot is called every time Reload is called to ensure that TreeViewItems 
            // are created from data. Here we create a fixed set of items. In a real world example,
            // a data model should be passed into the TreeView and the items created from the model.

            // This section illustrates that IDs should be unique. The root item is required to 
            // have a depth of -1, and the rest of the items increment from that.
            var root = new TreeViewItem {id = 0, depth = -1, displayName = "Root"};
            var allItems = new List<TreeViewItem> 
            {
                new TreeViewItem {id = 1, depth = 0, displayName = "Animals"},
                new TreeViewItem {id = 2, depth = 0, displayName = "Mammals"},
                new TreeViewItem {id = 3, depth = 0, displayName = "Tiger"},
                new TreeViewItem {id = 4, depth = 0, displayName = "Elephant"},
                new TreeViewItem {id = 5, depth = 0, displayName = "Okapi"},
                new TreeViewItem {id = 6, depth = 0, displayName = "Armadillo"},
                new TreeViewItem {id = 7, depth = 0, displayName = "Reptiles"},
                new TreeViewItem {id = 8, depth = 0, displayName = "Crocodile"},
                new TreeViewItem {id = 9, depth = 0, displayName = "Lizard"},
            };
            
            // Utility method that initializes the TreeViewItem.children and .parent for all items.
            SetupParentsAndChildrenFromDepths (root, allItems);
            
            // Return root of the tree
            return root;
        }

        protected override void RowGUI(RowGUIArgs args)
        {
            if (b == false)
            {
                base.RowGUI(args);
                return;
            }
            if (args.item == null)
            {
                base.RowGUI(args);
            }
            else
            {
                for (int i = 0; i < args.GetNumVisibleColumns(); ++i)
                {
                    CellGUI(args.GetCellRect(i), args.item, args.GetColumn(i), ref args);
                }
            }
            
        }

        private void CellGUI(Rect cellRect, TreeViewItem item, int column, ref RowGUIArgs args)
        {
            CenterRectUsingSingleLineHeight(ref cellRect);
            if (column == 0)
            {
                EditorGUI.LabelField(cellRect, item.displayName);
            }
            else if (column == 1)
            {
                EditorGUI.LabelField(cellRect, "b");
            }
        }
    }
}