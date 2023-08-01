using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Framework.Editor
{
    public class AssetsDebuggerWindow : EditorWindow
    {
        [MenuItem("Tools/Debugger Window")]
        public static void OpenDebugger()
        {
            var window = GetWindow<AssetsDebuggerWindow>();
            window.titleContent = new GUIContent("Assets Debugger");
            window.minSize = new Vector2(430, 250);
            window.Show();
        }

        private AssetsDebuggerTreeView treeView;
        
        [SerializeField]
        private TreeViewState treeViewState;
        
        private AssetsDebuggerTreeView treeView2;
        
        [SerializeField]
        private TreeViewState treeViewState2;

        private AssetsReporterTreeView assetsReporterTreeView;
        private TreeViewState assetsReporterTreeViewState;

        private AssetsReporter reporter;

        private float splitterPos;
        private Rect splitterRect;
        private bool dragging;
        private const float SplitterHeight = 3;
        private Vector2 lScrollPosition;
        private Vector2 rScrollPosition;

        private void OnEnable()
        {
            if (treeViewState == null)
            {
                treeViewState = new TreeViewState();
            }

            treeView = new AssetsDebuggerTreeView(treeViewState);
            
            if (treeViewState2 == null)
            {
                treeViewState2 = new TreeViewState();
            }

            if (assetsReporterTreeViewState == null)
            {
                assetsReporterTreeViewState = new TreeViewState();
            }

            var c = new MultiColumnHeaderState(GetColumns());
            treeView2 = new AssetsDebuggerTreeView(treeViewState2, c);

            assetsReporterTreeView = new AssetsReporterTreeView(reporter, assetsReporterTreeViewState, AssetsReporterTreeView.GetMultiColumnHeader());

            splitterPos = position.height * 0.66f;
        }
        
        static MultiColumnHeaderState.Column[] GetColumns()
        {
            var retVal = new[]
            {
                new MultiColumnHeaderState.Column(),
                new MultiColumnHeaderState.Column(),
                new MultiColumnHeaderState.Column(),
            };

            int counter = 0;

            retVal[counter].headerContent = new GUIContent("Group Name \\ Addressable Name", "Address used to load asset at runtime");
            retVal[counter].minWidth = 100;
            retVal[counter].width = 260;
            retVal[counter].maxWidth = 10000;
            retVal[counter].headerTextAlignment = TextAlignment.Left;
            retVal[counter].canSort = true;
            retVal[counter].autoResize = true;
            counter++;

            retVal[counter].headerContent = new GUIContent("Path", "Current Path of asset");
            retVal[counter].minWidth = 100;
            retVal[counter].width = 150;
            retVal[counter].maxWidth = 10000;
            retVal[counter].headerTextAlignment = TextAlignment.Left;
            retVal[counter].canSort = true;
            retVal[counter].autoResize = true;
            counter++;

            retVal[counter].headerContent = new GUIContent("Labels", "Assets can have multiple labels");
            retVal[counter].minWidth = 20;
            retVal[counter].width = 160;
            retVal[counter].maxWidth = 1000;
            retVal[counter].headerTextAlignment = TextAlignment.Left;
            retVal[counter].canSort = true;
            retVal[counter].autoResize = true;

            return retVal;
        }

        private void OnGUI()
        {
            GUILayout.BeginVertical();

            GUILayout.BeginScrollView(lScrollPosition, GUILayout.Height(splitterPos), GUILayout.MaxHeight(splitterPos), GUILayout.MinHeight(splitterPos));
            treeView.OnGUI(new Rect(0, 0, position.width, splitterPos));
            GUILayout.EndScrollView();

            GUILayout.Box("", GUILayout.Height(SplitterHeight), GUILayout.MaxHeight(SplitterHeight), GUILayout.MinHeight(SplitterHeight), GUILayout.ExpandWidth(true));
            splitterRect = GUILayoutUtility.GetLastRect();
            EditorGUIUtility.AddCursorRect(splitterRect, MouseCursor.ResizeVertical);

            rScrollPosition = GUILayout.BeginScrollView(rScrollPosition, GUILayout.ExpandHeight(true));
            treeView2.OnGUI(new Rect(0, 0, position.width, position.height - splitterPos - SplitterHeight - 10));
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
                            splitterPos = Mathf.Clamp(splitterPos, position.height * 0.2f, position.height * 0.8f);
                            Repaint();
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
    }
}