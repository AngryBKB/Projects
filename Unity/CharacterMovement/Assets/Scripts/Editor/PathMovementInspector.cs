using System.Globalization;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PathMovement), true)]
public class PathMovementInspector : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (Application.isPlaying)
        {
            var pathMovement = (PathMovement)target;
            EditorGUILayout.LabelField("State", pathMovement.GetState().ToString());
            EditorGUILayout.LabelField("Velocity" + pathMovement.velocity);
            EditorGUILayout.LabelField("Angular Velocity" + pathMovement.angularVelocity);
            EditorGUILayout.LabelField("Waiting Time", pathMovement.GetWaitingTime().ToString(CultureInfo.InvariantCulture));
            EditorGUILayout.LabelField("Moving Time", pathMovement.GetMovingTime().ToString(CultureInfo.InvariantCulture));
            EditorGUILayout.LabelField("Target Distance", pathMovement.GetTargetDistance().ToString(CultureInfo.InvariantCulture));
            EditorGUILayout.LabelField("Current Move Direction", pathMovement.GetCurrentMoveDirection().ToString());
            EditorGUILayout.Space();
        }
    }

    private void OnSceneGUI()
    {
        var pathMovement = (PathMovement)target;
        var offset = pathMovement.GetOriginPosition();

        var elements = pathMovement.GetElements();
        for (var i = 0; i < elements.Count; i++)
        {
            EditorGUI.BeginChangeCheck();

            var startPoint = offset + elements[i].position;
            var point = Handles.FreeMoveHandle(startPoint, Quaternion.identity, 1, Vector3.zero, Handles.CircleHandleCap);
            Handles.Label(startPoint + new Vector3(0.3f, -0.3f, 0), i.ToString());

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(target, "move handle");
                elements[i].position = point - offset;
            }
        }
    }
}