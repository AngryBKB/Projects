using System.Globalization;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CharacterMovement))]
public class CharacterMovementInspector : Editor
{
    public override void OnInspectorGUI()
    {
        if (EditorApplication.isPlaying)
        {
            var movement = (CharacterMovement)target;
            var mode = movement.GetMovementMode();
            var modeStr = mode.ToString();
            if (mode == MovementMode.Falling)
            {
                modeStr += movement.isFallingUp() ? " Up" : " Down";
            }

            EditorGUILayout.LabelField("Mode: " + modeStr);

            var groundHitInfo = movement.GetGroundHitInfo();
            EditorGUILayout.LabelField("Is Ground", groundHitInfo.isOnGround.ToString());
            EditorGUILayout.LabelField("Is Stable Ground", groundHitInfo.isStableGround.ToString());

            var slopAngle = groundHitInfo.isOnGround ? Vector3.Angle(groundHitInfo.normal, movement.transform.up) : 0;
            EditorGUILayout.LabelField("Slop Angle", slopAngle.ToString(CultureInfo.InvariantCulture));

            EditorGUILayout.Space();
        }

        base.OnInspectorGUI();
    }
}