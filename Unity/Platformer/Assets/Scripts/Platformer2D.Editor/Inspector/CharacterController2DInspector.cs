using System.Globalization;
using UnityEditor;
using UnityEngine;

namespace Platformer2D.Editor
{
    [CustomEditor (typeof(CharacterController2D))]
    [CanEditMultipleObjects]
    public class CharacterController2DInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            if (Application.isPlaying)
            {
                var controller = (CharacterController2D)target;
                EditorGUILayout.LabelField("State:");
                EditorGUILayout.LabelField("Grounded",controller.State.isGrounded.ToString());
                EditorGUILayout.LabelField("Falling", controller.State.isFalling.ToString());
                
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Colliding Left",controller.State.isCollidingLeft.ToString());
                EditorGUILayout.LabelField("Colliding Right",controller.State.isCollidingRight.ToString());
                EditorGUILayout.LabelField("Colliding Above",controller.State.isCollidingAbove.ToString());
                EditorGUILayout.LabelField("Colliding Below",controller.State.isGrounded.ToString());
                EditorGUILayout.LabelField("On OneWayPlatform",controller.State.isOnOneWayPlatform.ToString());
                EditorGUILayout.LabelField("On MovingPlatform",controller.State.isOnMovingPlatform.ToString());

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Speed", controller.Speed.ToString());
                EditorGUILayout.LabelField("Speed Length", controller.Speed.magnitude.ToString(CultureInfo.InvariantCulture)); 
                EditorGUILayout.LabelField("Movement Direction", controller.MovementDirection.ToString());
                EditorGUILayout.LabelField("Ground Distance", controller.State.groundDistance.ToString(CultureInfo.InvariantCulture));
                //EditorGUILayout.LabelField("Lateral Slop Angle", controller.State.lateralSlopeAngle.ToString(CultureInfo.InvariantCulture));
                EditorGUILayout.LabelField("Below Slop Angle", controller.State.belowSlopeAngle.ToString(CultureInfo.InvariantCulture));
                EditorGUILayout.Space();
            }
            
            base.OnInspectorGUI();	
        }
    }
}