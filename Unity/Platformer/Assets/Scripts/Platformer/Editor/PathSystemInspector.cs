using UnityEditor;
using UnityEngine;

namespace Platformer.Editor
{
    [CustomEditor(typeof(PathSystem), true)]
    public class PathSystemInspector : UnityEditor.Editor
    {
        private void OnSceneGUI()
        {
            var pathSystem = (PathSystem)target;
            var transform = pathSystem.transform;
    
            var elements = pathSystem.GetElements();
            var count = elements.Count;
            for (var i = 0; i < count; i++)
            {
                EditorGUI.BeginChangeCheck();

                var element = elements[i];
                var point = transform.TransformPoint(element.position);
                point = Handles.FreeMoveHandle(point, Quaternion.identity, 0.2f, Vector3.zero, Handles.CircleHandleCap);
                Handles.Label(point + new Vector3(0.3f, -0.3f, 0), i.ToString());
    
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(target, "move handle");
                    element.position = transform.InverseTransformPoint(point);
                    elements[i] = element;
                }
            }
        }
    }
}