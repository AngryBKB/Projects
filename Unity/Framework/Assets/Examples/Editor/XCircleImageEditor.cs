using UnityEditor;
using UnityEditor.UI;

namespace Examples.Editor
{
    [CustomEditor(typeof(XCircleImage))]
    public class XCircleImageEditor : GraphicEditor
    {
        private SerializedProperty textureProp;
        private SerializedProperty sizeProp;
        private SerializedProperty rotationProp;
        private SerializedProperty distancesProp;

        protected override void OnEnable()
        {
            base.OnEnable();
            textureProp = serializedObject.FindProperty("m_Texture");
            sizeProp = serializedObject.FindProperty("size");
            rotationProp = serializedObject.FindProperty("rotation");
            distancesProp = serializedObject.FindProperty("distances");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(textureProp);
            AppearanceControlsGUI();
            RaycastControlsGUI();
            MaskableControlsGUI();

            EditorGUILayout.Space();
            
            EditorGUILayout.PropertyField(sizeProp);
            EditorGUILayout.PropertyField(rotationProp);
            EditorGUILayout.PropertyField(distancesProp);
            serializedObject.ApplyModifiedProperties();
        }
    }
}