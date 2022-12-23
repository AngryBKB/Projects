using UnityEditor;

[CustomEditor(typeof(CharacterMovement))]
public class CharacterMovementInspector : Editor
{
    public override void OnInspectorGUI()
    {
        if (EditorApplication.isPlaying)
        {
            var movement = target as CharacterMovement;
            EditorGUILayout.LabelField("Mode: " + movement.GetMovementMode());
            EditorGUILayout.LabelField("Is Ground: " + movement.GetGroundHitInfo().isOnGround);
            
            EditorGUILayout.Space();
        }

        base.OnInspectorGUI();
    }
}