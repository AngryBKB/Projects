using UnityEditor;

namespace Platformer.Editor
{
    [CustomEditor(typeof(CameraBrain))]
    public class CameraBrainInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (EditorApplication.isPlaying)
            {
                EditorGUILayout.Space();
                
                var brain = target as CameraBrain;
                var liveCamera = brain.GetLiveCamera();
                if (liveCamera is GameCamera gameCamera)
                {
                    EditorGUILayout.ObjectField("Live Camera", gameCamera, typeof(GameCamera), false);
                }
            }
        }
    }
}