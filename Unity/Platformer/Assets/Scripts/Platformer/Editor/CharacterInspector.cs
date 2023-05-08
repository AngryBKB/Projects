using UnityEditor;

namespace Platformer.Editor
{
    [CustomEditor(typeof(Character), true)]
    public class CharacterInspector : RuntimeEditor
    {
        protected override void OnRuntimeInspectorGUI()
        {
            base.OnRuntimeInspectorGUI();

            var character = (Character)target;
            EditorGUILayout.LabelField("Jump Count", character.GetJumpCount().ToString());
        }
    }
}