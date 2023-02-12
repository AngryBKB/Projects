using UnityEditor;

namespace Platformer.Editor
{
    [CustomEditor(typeof(Character), true)]
    public class CharacterInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (EditorApplication.isPlaying)
            {
                EditorGUILayout.Space();

                var character = (Character)target;
                EditorGUILayout.LabelField("Jump Count", character.GetJumpCount().ToString());
            }
        }
    }
}