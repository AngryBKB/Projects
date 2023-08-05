using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class AssetsDebuggerWindow : EditorWindow
    {
        [MenuItem("Tools/Assets/Debugger Window", priority = 4)]
        public static void OpenDebugger()
        {
            var window = GetWindow<AssetsDebuggerWindow>();
            window.titleContent = new GUIContent("Debugger Window");
            window.minSize = new Vector2(430, 250);
            window.Show();
        }
    }
}