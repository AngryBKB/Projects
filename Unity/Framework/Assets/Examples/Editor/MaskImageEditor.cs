using UnityEditor;
using UnityEditor.UI;

namespace Examples.Editor
{
    [CustomEditor(typeof(MaskImage), true)]
    [CanEditMultipleObjects]
    public class MaskImageEditor : GraphicEditor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            //EditorGUILayout.PropertyField(m_Script);
            //AppearanceControlsGUI();
            RaycastControlsGUI();
            serializedObject.ApplyModifiedProperties();
        }
    }
}