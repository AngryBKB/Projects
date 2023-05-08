using UnityEditor;

namespace Platformer.Editor
{
    public class RuntimeEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            if (EditorApplication.isPlaying)
            {
                EditorGUILayout.Space();
                OnRuntimeInspectorGUI();
            }
        }

        protected virtual void OnRuntimeInspectorGUI()
        {
            
        }
    }
}