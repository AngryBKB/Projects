using UnityEditor;
using UnityEngine;

namespace Platformer2D.Editor
{
    [CustomEditor(typeof(Character2D))]
    public class Character2DInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            if (Application.isPlaying)
            {
                var character = (Character2D)target;
                EditorGUILayout.LabelField("Face Direction", character.FaceDirection.ToString());
                EditorGUILayout.Space();
            }
            
            base.OnInspectorGUI();	
        }
    }
}