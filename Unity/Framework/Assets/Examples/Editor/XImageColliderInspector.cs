using UnityEditor;
using ImageEditor = UnityEditor.UI.ImageEditor;

namespace Examples.Editor
{
    [CustomEditor(typeof(XImageCollider))]
    public class XImageColliderInspector : ImageEditor
    {
        private SerializedProperty colliderProp;

        protected override void OnEnable()
        {
            base.OnEnable();
            colliderProp = serializedObject.FindProperty("collider2D");
        }
        
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(colliderProp);

            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.Space();

            base.OnInspectorGUI();
        }
    }
}