using Framework.Core;
using UnityEditor;
using UnityEditor.UI;

namespace Framework.Editor {
    [CustomEditor(typeof(XButton), true)]
    [CanEditMultipleObjects]
    public class XButtonEditor : ButtonEditor {
        private SerializedProperty soundPathProp;
        private SerializedProperty enableSoundProp;

        protected override void OnEnable() {
            base.OnEnable();
            soundPathProp = serializedObject.FindProperty("soundPath");
            enableSoundProp = serializedObject.FindProperty("enableSound");
        }

        public override void OnInspectorGUI() {
            serializedObject.Update();
            
            EditorGUILayout.PropertyField(soundPathProp);
            EditorGUILayout.PropertyField(enableSoundProp);
            
            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.Space();
        
            base.OnInspectorGUI();
        }
    }
}