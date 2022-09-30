using UnityEditor;
using UnityEngine;

namespace Platformer.Common.Editor
{
    [CustomEditor(typeof(PathMovement), true)]
    public class PathMovementInspector : UnityEditor.Editor
    {
        // public override void OnInspectorGUI()
        // {
        //     if (Application.isPlaying)
        //     {
        //         var pathMovement = (PathMovement)target;
        //         //EditorGUILayout.LabelField("target distance", pathMovement.TargetDistance.ToString(CultureInfo.InvariantCulture));
        //         //EditorGUILayout.LabelField("waiting time", pathMovement.WaitingTime.ToString(CultureInfo.InvariantCulture));
        //         EditorGUILayout.Space();
        //     }
        //     
        //     base.OnInspectorGUI();
        // }

        private void OnSceneGUI()
        {
            var pathMovement = (PathMovement)target;
            var offset = pathMovement.OriginPosition;

            for (var i = 0; i < pathMovement.elements.Count; i++)
            {
                EditorGUI.BeginChangeCheck();

                var startPoint = offset + pathMovement.elements[i].position;
                var point = Handles.FreeMoveHandle(startPoint, Quaternion.identity, 1, Vector3.zero, Handles.CircleHandleCap);
                Handles.Label(startPoint + new Vector3(0.3f, -0.3f, 0), i.ToString());

                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(target, "move handle");
                    pathMovement.elements[i].position = point - offset;
                }
            }
        }
    }
}