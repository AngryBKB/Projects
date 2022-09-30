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
                EditorGUILayout.LabelField("Grounded",controller.state.isGrounded.ToString());
                EditorGUILayout.LabelField("Falling", controller.state.isFalling.ToString());
                
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Colliding Left",controller.state.isCollidingLeft.ToString());
                EditorGUILayout.LabelField("Colliding Right",controller.state.isCollidingRight.ToString());
                EditorGUILayout.LabelField("Colliding Above",controller.state.isCollidingAbove.ToString());
                EditorGUILayout.LabelField("Colliding Below",controller.state.isGrounded.ToString());

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Speed", controller.Speed.ToString());
                EditorGUILayout.LabelField("Speed Length", controller.Speed.magnitude.ToString(CultureInfo.InvariantCulture)); 
                EditorGUILayout.LabelField("Movement Direction", controller.MovementDirection.ToString());
                EditorGUILayout.LabelField("Ground Distance", controller.state.groundDistance.ToString(CultureInfo.InvariantCulture));
                //EditorGUILayout.LabelField("Lateral Slop Angle", controller.state.lateralSlopeAngle.ToString(CultureInfo.InvariantCulture));
                EditorGUILayout.LabelField("Below Slop Angle", controller.state.belowSlopeAngle.ToString(CultureInfo.InvariantCulture));
                EditorGUILayout.Space();
            }
            
            base.OnInspectorGUI();	
        }
    }
}