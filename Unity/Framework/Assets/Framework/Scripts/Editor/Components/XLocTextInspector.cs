using Framework.Core.Game;
using UnityEditor;
using TextEditor = UnityEditor.UI.TextEditor;

namespace Framework.Editor
{
    [CustomEditor(typeof(XLocText), true)]
    [CanEditMultipleObjects]
    public class XLocTextInspector : TextEditor
    {
        private SerializedProperty keyProp;

        protected override void OnEnable()
        {
            base.OnEnable();
            keyProp = serializedObject.FindProperty("key");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(keyProp);

            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.Space();

            base.OnInspectorGUI();
        }
    }
}