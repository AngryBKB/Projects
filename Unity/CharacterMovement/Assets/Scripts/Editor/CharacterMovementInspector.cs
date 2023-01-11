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
                modeStr += movement.IsFallingUp() ? " Up" : " Down";
            }

            EditorGUILayout.LabelField("Mode", modeStr);
            EditorGUILayout.LabelField("Current Gravity", movement.GetGravity().ToString());

            var groundHitInfo = movement.GetGroundHitInfo();
            EditorGUILayout.LabelField("Is Ground", groundHitInfo.isOnGround.ToString());
            EditorGUILayout.LabelField("Is Stable Ground", groundHitInfo.isStableGround.ToString());
            EditorGUILayout.ObjectField("Ground Collider", groundHitInfo.collider, typeof(Collider), false);
            if (groundHitInfo.collider == null)
            {
                Debug.LogError(1);
            }
            else if (groundHitInfo.collider.gameObject.layer == 13)
            {
                Debug.LogError(2);
            }

            var slopAngle = groundHitInfo.isOnGround ? Vector3.Angle(groundHitInfo.normal, movement.transform.up) : 0;
            EditorGUILayout.LabelField("Slop Angle", slopAngle.ToString(CultureInfo.InvariantCulture));
            EditorGUILayout.LabelField("Is On Ledge Empty Side", movement.GetGroundHitInfo().isOnLedgeEmptySide.ToString());
            
            EditorGUILayout.LabelField("Left Jump Count", movement.GetLeftJumpCount().ToString());
            EditorGUILayout.LabelField("Submergence", movement.GetWaterHitInfo().submergence.ToString(CultureInfo.InvariantCulture));
            
            EditorGUILayout.Space();
        }

        base.OnInspectorGUI();
    }
}