using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Platformer.Editor
{
    [CustomEditor(typeof(CharacterMovement), true)]
    public class CharacterMovementInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            
            if (EditorApplication.isPlaying)
            {
                EditorGUILayout.Space();
                
                var movement = (CharacterMovement)target;
                var mode = movement.GetMovementMode();
                var modeStr = mode.ToString();
                if (mode == MovementMode.Falling)
                {
                    modeStr += movement.IsFallingUp() ? " Up" : " Down";
                }
                else if (mode == MovementMode.Custom)
                {
                    modeStr += " " + movement.GetCustomMovementMode();
                }
    
                EditorGUILayout.LabelField("Mode", modeStr);

                var velocity = movement.GetVelocity();
                EditorGUILayout.LabelField("Velocity", $"{velocity}  {velocity.magnitude:F}");
                EditorGUILayout.LabelField("Gravity", movement.GetGravity().ToString());
    
                var groundHitInfo = movement.GetGroundInfo();
                EditorGUILayout.LabelField("Is Ground", groundHitInfo.isOnGround.ToString());
                EditorGUILayout.LabelField("Is Stable Ground", groundHitInfo.isStableGround.ToString());
                EditorGUILayout.ObjectField("Ground Collider", groundHitInfo.collider, typeof(Collider), false);
                
                var slopAngle = groundHitInfo.isOnGround ? Vector3.Angle(groundHitInfo.normal, movement.transform.up) : 0;
                EditorGUILayout.LabelField("Slop Angle", slopAngle.ToString(CultureInfo.InvariantCulture));
                
                EditorGUILayout.LabelField("Submergence", movement.GetWaterInfo().submergence.ToString(CultureInfo.InvariantCulture));
                
                EditorGUILayout.Space();
            }
        }
    }
}
