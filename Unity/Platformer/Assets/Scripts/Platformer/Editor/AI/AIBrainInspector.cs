using BehaviorDesigner.Editor;
using UnityEditor;

namespace Platformer.Editor
{
    [CustomEditor(typeof(AIBrain))]
    public class AIBrainInspector : BehaviorInspector
    {
        public override void OnInspectorGUI()
        {
            var asset = serializedObject.FindProperty("asset");
            EditorGUILayout.PropertyField(asset);

            base.OnInspectorGUI();
        }
    }
}