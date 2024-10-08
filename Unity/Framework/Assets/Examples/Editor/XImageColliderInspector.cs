using UnityEditor;
using UnityEngine;
using ImageEditor = UnityEditor.UI.ImageEditor;

namespace Examples.Editor
{
    [CustomEditor(typeof(XImageCollider))]
    public class XImageColliderInspector : ImageEditor
    {
        private SerializedProperty colliderProp;
        private GUIContent label;
        
        protected override void OnEnable()
        {
            base.OnEnable();
            colliderProp = serializedObject.FindProperty("collider2D");
            label = new GUIContent("Collider2D");
        }
        
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(colliderProp, label);

            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.Space();

            base.OnInspectorGUI();
        }
    }
}