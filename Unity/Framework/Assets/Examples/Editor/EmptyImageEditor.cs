using UnityEditor;
using UnityEditor.UI;

namespace Examples.Editor
{
    [CustomEditor(typeof(EmptyImage), true)]
    [CanEditMultipleObjects]
    public class EmptyImageEditor : GraphicEditor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            //EditorGUILayout.PropertyField(m_Script);
            //AppearanceControlsGUI();
            RaycastControlsGUI();
            MaskableControlsGUI();
            serializedObject.ApplyModifiedProperties();
        }
    }
}