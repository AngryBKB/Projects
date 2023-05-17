using UnityEditor;

namespace Platformer.Editor
{
    [CustomEditor(typeof(CameraBrain))]
    public class CameraBrainInspector : RuntimeEditor
    {
        protected override void OnRuntimeInspectorGUI()
        {
            base.OnRuntimeInspectorGUI();

            var brain = (CameraBrain)target;
            var liveCamera = brain.GetLiveCamera();
            if (liveCamera is CameraBase virtualCamera)
            {
                EditorGUILayout.ObjectField("Live Camera", virtualCamera, typeof(CameraBase), false);
            }
        }
    }
}