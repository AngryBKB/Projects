using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Platformer.Editor
{
    [CustomEditor(typeof(CharacterMovement))]
    public class CharacterMovementInspector : UnityEditor.Editor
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
                EditorGUILayout.LabelField("Velocity", $"{movement.GetVelocity()}  {movement.GetVelocity().magnitude:F}");
                EditorGUILayout.LabelField("Gravity", movement.GetGravity().ToString());
    
                var groundHitInfo = movement.GetGroundInfo();
                EditorGUILayout.LabelField("Is Ground", groundHitInfo.isOnGround.ToString());
                EditorGUILayout.LabelField("Is Stable Ground", groundHitInfo.isStableGround.ToString());
                EditorGUILayout.ObjectField("Ground Collider", groundHitInfo.collider, typeof(Collider), false);
                
                var slopAngle = groundHitInfo.isOnGround ? Vector3.Angle(groundHitInfo.normal, movement.transform.up) : 0;
                EditorGUILayout.LabelField("Slop Angle", slopAngle.ToString(CultureInfo.InvariantCulture));
                
                EditorGUILayout.LabelField("Left Jump Count", movement.GetLeftJumpCount().ToString());
                EditorGUILayout.LabelField("Submergence", movement.GetWaterInfo().submergence.ToString(CultureInfo.InvariantCulture));
                
                EditorGUILayout.Space();
            }
    
            base.OnInspectorGUI();
        }
    }
}
