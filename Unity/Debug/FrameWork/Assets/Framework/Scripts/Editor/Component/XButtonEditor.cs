using Framework.Core;
using UnityEditor;
using UnityEditor.UI;

namespace Framework.Editor {
    [CustomEditor(typeof(XButton), true)]
    [CanEditMultipleObjects]
    public class XButtonEditor : ButtonEditor {
        private SerializedProperty buttonSoundPathProp;
        private SerializedProperty enableButtonSoundProp;

        protected override void OnEnable() {
            base.OnEnable();
            
            buttonSoundPathProp = serializedObject.FindProperty("buttonSoundPath");
            enableButtonSoundProp = serializedObject.FindProperty("enableButtonSound");
        }

        public override void OnInspectorGUI() {
            serializedObject.Update();
            
            EditorGUILayout.PropertyField(buttonSoundPathProp);
            EditorGUILayout.PropertyField(enableButtonSoundProp);
            
            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.Space();
        
            base.OnInspectorGUI();
        }
    }
}