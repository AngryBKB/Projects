using UnityEditor;

namespace Examples.Editor
{
    [CustomEditor(typeof(RPGEffectActor))]
    public class RPGEffectActorInspector : UnityEditor.Editor
    {
        private SerializedProperty policyProp;
        private SerializedProperty triggerPolicyProp;
        private SerializedProperty radiusProp;
        private SerializedProperty intervalProp;
        private SerializedProperty gameplayEffectsProp;

        private void OnEnable()
        {
            policyProp = serializedObject.FindProperty("policy");
            triggerPolicyProp = serializedObject.FindProperty("triggerPolicy");
            radiusProp = serializedObject.FindProperty("radius");
            intervalProp = serializedObject.FindProperty("interval");
            gameplayEffectsProp = serializedObject.FindProperty("gameplayEffects");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(policyProp);

            var policy = (RPGEffectActor.RPGEffectActorExecutingPolicy)policyProp.enumValueIndex;
            if (policy == RPGEffectActor.RPGEffectActorExecutingPolicy.Trigger)
            {
                EditorGUILayout.PropertyField(triggerPolicyProp);
            }
            else
            {
                EditorGUILayout.PropertyField(radiusProp);
                EditorGUILayout.PropertyField(intervalProp);
            }
            
            EditorGUILayout.PropertyField(gameplayEffectsProp);

            serializedObject.ApplyModifiedProperties();
        }
    }
}