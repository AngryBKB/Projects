using Framework.Core;
using UnityEditor;
using UnityEditor.AnimatedValues;
using UnityEditor.UI;

namespace Framework.Editor
{
    [CustomEditor(typeof(XButton), true)]
    [CanEditMultipleObjects]
    public class XButtonEditor : ButtonEditor
    {
        private SerializedProperty enableSoundProp;
        private SerializedProperty soundPathProp;

        private AnimBool enableSoundAnim;
        
        protected override void OnEnable()
        {
            base.OnEnable();
            enableSoundProp = serializedObject.FindProperty("enableSound");
            soundPathProp = serializedObject.FindProperty("soundPath");

            enableSoundAnim = new AnimBool(enableSoundProp.boolValue);
            enableSoundAnim.valueChanged.AddListener(Repaint);
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(enableSoundProp);
            
            enableSoundAnim.target = enableSoundProp.boolValue;
            if (EditorGUILayout.BeginFadeGroup(enableSoundAnim.faded))
            {
                ++EditorGUI.indentLevel;
                {
                    EditorGUILayout.PropertyField(soundPathProp);
                }
                --EditorGUI.indentLevel;
            }
            
            EditorGUILayout.EndFadeGroup();

            serializedObject.ApplyModifiedProperties();
            EditorGUILayout.Space();

            base.OnInspectorGUI();
        }
    }
}