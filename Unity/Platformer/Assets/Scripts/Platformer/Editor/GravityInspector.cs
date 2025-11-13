using UnityEditor;

namespace Platformer.Editor
{
    [CustomEditor(typeof(Gravity), true)]
    public class GravityInspector : RuntimeEditor
    {
        protected override void OnRuntimeInspectorGUI()
        {
            var gravity = (Gravity)target;
            var gravityVolumes = gravity.GetGravityVolumes();
            var position = gravity.transform.position;
            var rotation = gravity.transform.rotation;
            EditorGUILayout.LabelField("Gravity Volumes:");
            foreach (var volume in gravityVolumes)
            {
                EditorGUILayout.LabelField(volume.name, volume.GetGravity(position, rotation).ToString());
            }
        }
    }
}