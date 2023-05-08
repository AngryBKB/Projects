using UnityEditor;

namespace Platformer.Editor
{
    [CustomEditor(typeof(GameState))]
    public class GameStateInspector : RuntimeEditor
    {
        protected override void OnRuntimeInspectorGUI()
        {
            base.OnRuntimeInspectorGUI();

            var gameState = (GameState)target;
            EditorGUILayout.LabelField("Time", gameState.GetTime().ToString("F"));
        }
    }
}