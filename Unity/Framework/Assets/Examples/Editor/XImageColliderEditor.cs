using UnityEditor;
using UnityEngine;
using ImageEditor = UnityEditor.UI.ImageEditor;

namespace Examples.Editor
{
    [CustomEditor(typeof(XImageCollider))]
    public class XImageColliderEditor : ImageEditor
    {
        private SerializedProperty colliderProp;
        private GUIContent label;
        
        protected override void OnEnable()
        {
            base.OnEnable();
            colliderProp = serializedObject.FindProperty("cachedCollider");
            label = new GUIContent("Collider");
        }
        
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(colliderProp, label);

            serializedObject.ApplyModifiedProperties();

            base.OnInspectorGUI();
        }
    }
}