using UnityEditor;
using UnityEditor.UI;

namespace Examples.Editor
{
    [CustomEditor(typeof(RaycastTargetGraphic), true)]
    [CanEditMultipleObjects]
    public class RaycastTargetGraphicEditor : GraphicEditor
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
