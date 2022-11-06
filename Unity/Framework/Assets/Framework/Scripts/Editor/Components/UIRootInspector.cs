using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomEditor(typeof(UIRoot), true)]
    [CanEditMultipleObjects]
    public class UIRootInspector : UnityEditor.Editor
    {
        [MenuItem("Tools/Creat UI Root")]
        private static void CreateUIRoot()
        {
            var root = UIRoot.CreateUIRoot();
            Selection.activeGameObject = root.gameObject;
            Undo.RegisterCreatedObjectUndo(root, $"Create {root.name}");
        }

        public override void OnInspectorGUI()
        {
            GUI.enabled = false;
            base.OnInspectorGUI();
            GUI.enabled = true;
        }
    }
}