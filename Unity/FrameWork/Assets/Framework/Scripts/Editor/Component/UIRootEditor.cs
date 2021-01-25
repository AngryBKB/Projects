using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomEditor(typeof(UIRoot), true)]
    [CanEditMultipleObjects]
    public class UIRootEditor : UnityEditor.Editor
    {
        [MenuItem("Tools/Creat UI Root")]
        private static void CreateUIRoot() {
            UIRoot.CreateUIRoot();
        }
        
        public override void OnInspectorGUI()
        {
            GUI.enabled = false;
            base.OnInspectorGUI();
            GUI.enabled = true;
        }
    }
}