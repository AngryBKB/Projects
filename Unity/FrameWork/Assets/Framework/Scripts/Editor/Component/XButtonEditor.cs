using Framework.Core;
using UnityEditor;
using UnityEditor.UI;

namespace Framework.Editor {
    [CustomEditor(typeof(XButton), true)]
    [CanEditMultipleObjects]
    public class XButtonEditor : ButtonEditor {
        private SerializedProperty buttonSoundPathProp;

        protected override void OnEnable() {
            base.OnEnable();
            buttonSoundPathProp = serializedObject.FindProperty("buttonSoundPath");
        }

        public override void OnInspectorGUI() {
            serializedObject.Update();
            EditorGUILayout.PropertyField(buttonSoundPathProp);
            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.Space();
        
            base.OnInspectorGUI();
        }
    }
}