using UnityEditor;

namespace Platformer.Editor
{
    [CustomEditor(typeof(GameState))]
    public class GameStateInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (EditorApplication.isPlaying)
            {
                EditorGUILayout.Space();

                var gameState = (GameState)target;
                EditorGUILayout.LabelField("Time", gameState.GetTime().ToString("F"));
            }
        }
    }
}