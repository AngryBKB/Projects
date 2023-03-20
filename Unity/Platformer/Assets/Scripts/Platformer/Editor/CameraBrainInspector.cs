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
                
                var brain = (CameraBrain)target;
                var liveCamera = brain.GetLiveCamera();
                if (liveCamera is VirtualCamera virtualCamera)
                {
                    EditorGUILayout.ObjectField("Live Camera", virtualCamera, typeof(VirtualCamera), false);
                }
            }
        }
    }
}