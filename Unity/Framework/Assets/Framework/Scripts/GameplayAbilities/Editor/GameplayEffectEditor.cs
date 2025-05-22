using UnityEditor;
using UnityEngine;

namespace Framework.GameplayAbilities.Editor
{
    [CustomEditor(typeof(GameplayEffect), true)]
    public class GameplayEffectEditor : UnityEditor.Editor
    {
        private SerializedProperty durationPolicyProp;
        private SerializedProperty durationMagnitudeProp;
        private SerializedProperty modifiersProp;
        private SerializedProperty executionsProp;
        private SerializedProperty conditionalGameplayEffectsProp;
        private SerializedProperty periodProp;
        private SerializedProperty executePeriodicEffectOnApplicationProp;
        private SerializedProperty periodicInhibitionPolicyProp;
        private SerializedProperty chanceToApplyToTargetProp;
        private SerializedProperty applicationRequirementsProp;
        private SerializedProperty overflowEffectsProp;
        private SerializedProperty denyOverflowApplicationProp;
        private SerializedProperty clearStackOnOverflowProp;
        private SerializedProperty prematureExpirationEffectClassesProp;
        private SerializedProperty routineExpirationEffectClassesProp;
        private SerializedProperty gameplayEffectTagsProp;
        private SerializedProperty ownedTagsContainerProp;
        private SerializedProperty ongoingTagRequirementsProp;
        private SerializedProperty applicationTagRequirementsProp;
        private SerializedProperty removalTagRequirementsProp;
        private SerializedProperty removeGameplayEffectsWithTagsProp;
        private SerializedProperty removeGameplayEffectQueryProp;
        private SerializedProperty grantedApplicationImmunityTagsProp;
        private SerializedProperty grantedApplicationImmunityQueryProp;
        private SerializedProperty stackingTypeProp;
        private SerializedProperty stackLimitCountProp;
        private SerializedProperty stackDurationRefreshPolicyProp;
        private SerializedProperty stackPeriodResetPolicyProp;
        private SerializedProperty stackExpirationPolicyProp;
        private SerializedProperty grantedAbilitiesProp;
        private SerializedProperty gameplayCuesProp;
        private SerializedProperty requireModifierSuccessToTriggerCuesProp;
        private SerializedProperty suppressStackingCuesProp;
        private SerializedProperty uiDataProp;
        private SerializedProperty gameplayEffectComponentsProp;

        private void OnEnable()
        {
            durationPolicyProp = serializedObject.FindProperty("durationPolicy");
            durationMagnitudeProp = serializedObject.FindProperty("durationMagnitude");
            modifiersProp = serializedObject.FindProperty("modifiers");
            executionsProp = serializedObject.FindProperty("executions");
            conditionalGameplayEffectsProp = serializedObject.FindProperty("conditionalGameplayEffects");
            periodProp = serializedObject.FindProperty("period");
            executePeriodicEffectOnApplicationProp = serializedObject.FindProperty("executePeriodicEffectOnApplication");
            periodicInhibitionPolicyProp = serializedObject.FindProperty("periodicInhibitionPolicy");
            chanceToApplyToTargetProp = serializedObject.FindProperty("chanceToApplyToTarget");
            applicationRequirementsProp = serializedObject.FindProperty("applicationRequirements");
            overflowEffectsProp = serializedObject.FindProperty("overflowEffects");
            denyOverflowApplicationProp = serializedObject.FindProperty("denyOverflowApplication");
            clearStackOnOverflowProp = serializedObject.FindProperty("clearStackOnOverflow");
            prematureExpirationEffectClassesProp = serializedObject.FindProperty("prematureExpirationEffectClasses");
            routineExpirationEffectClassesProp = serializedObject.FindProperty("routineExpirationEffectClasses");
            gameplayEffectTagsProp = serializedObject.FindProperty("gameplayEffectTags");
            ownedTagsContainerProp = serializedObject.FindProperty("ownedTagsContainer");
            ongoingTagRequirementsProp = serializedObject.FindProperty("ongoingTagRequirements");
            applicationTagRequirementsProp = serializedObject.FindProperty("applicationTagRequirements");
            removalTagRequirementsProp = serializedObject.FindProperty("removalTagRequirements");
            removeGameplayEffectsWithTagsProp = serializedObject.FindProperty("removeGameplayEffectsWithTags");
            removeGameplayEffectQueryProp = serializedObject.FindProperty("removeGameplayEffectQuery");
            grantedApplicationImmunityTagsProp = serializedObject.FindProperty("grantedApplicationImmunityTags");
            grantedApplicationImmunityQueryProp = serializedObject.FindProperty("grantedApplicationImmunityQuery");
            stackingTypeProp = serializedObject.FindProperty("stackingType");
            stackLimitCountProp = serializedObject.FindProperty("stackLimitCount");
            stackDurationRefreshPolicyProp = serializedObject.FindProperty("stackDurationRefreshPolicy");
            stackPeriodResetPolicyProp = serializedObject.FindProperty("stackPeriodResetPolicy");
            stackExpirationPolicyProp = serializedObject.FindProperty("stackExpirationPolicy");
            grantedAbilitiesProp = serializedObject.FindProperty("grantedAbilities");
            gameplayCuesProp = serializedObject.FindProperty("gameplayCues");
            requireModifierSuccessToTriggerCuesProp = serializedObject.FindProperty("requireModifierSuccessToTriggerCues");
            suppressStackingCuesProp = serializedObject.FindProperty("suppressStackingCues");
            uiDataProp = serializedObject.FindProperty("uiData");
            gameplayEffectComponentsProp = serializedObject.FindProperty("gameplayEffectComponents");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            Header("GameplayEffect");
            EditorGUILayout.PropertyField(durationPolicyProp);
            var durationPolicy = (GameplayEffectDurationType)durationPolicyProp.enumValueIndex;
            if (durationPolicy == GameplayEffectDurationType.HasDuration)
            {
                EditorGUILayout.PropertyField(durationMagnitudeProp);
            }

            EditorGUILayout.PropertyField(modifiersProp);
            EditorGUILayout.PropertyField(executionsProp);
            EditorGUILayout.PropertyField(conditionalGameplayEffectsProp);

            if (durationPolicy != GameplayEffectDurationType.Instant)
            {
                Header("Period");
                EditorGUILayout.PropertyField(periodProp);
                EditorGUILayout.PropertyField(executePeriodicEffectOnApplicationProp);
                EditorGUILayout.PropertyField(periodicInhibitionPolicyProp);
            }

            Header("Application");
            EditorGUILayout.PropertyField(chanceToApplyToTargetProp);
            EditorGUILayout.PropertyField(applicationRequirementsProp);
            
            Header("Overflow");
            EditorGUILayout.PropertyField(overflowEffectsProp);
            EditorGUILayout.PropertyField(denyOverflowApplicationProp);

            if (denyOverflowApplicationProp.boolValue)
            {
                EditorGUILayout.PropertyField(clearStackOnOverflowProp);
            }

            Header("Expiration");
            EditorGUILayout.PropertyField(prematureExpirationEffectClassesProp);
            EditorGUILayout.PropertyField(routineExpirationEffectClassesProp);
            
            Header("Tags");
            EditorGUILayout.PropertyField(gameplayEffectTagsProp);
            EditorGUILayout.PropertyField(ownedTagsContainerProp);
            EditorGUILayout.PropertyField(ongoingTagRequirementsProp);
            EditorGUILayout.PropertyField(applicationTagRequirementsProp);
            EditorGUILayout.PropertyField(removalTagRequirementsProp);
            EditorGUILayout.PropertyField(removeGameplayEffectsWithTagsProp);
            EditorGUILayout.PropertyField(removeGameplayEffectQueryProp);
            
            Header("Immunity");
            EditorGUILayout.PropertyField(grantedApplicationImmunityTagsProp);
            EditorGUILayout.PropertyField(grantedApplicationImmunityQueryProp);
            
            Header("Stacking");
            EditorGUILayout.PropertyField(stackingTypeProp);
            EditorGUILayout.PropertyField(stackLimitCountProp);
            EditorGUILayout.PropertyField(stackDurationRefreshPolicyProp);
            EditorGUILayout.PropertyField(stackPeriodResetPolicyProp);
            EditorGUILayout.PropertyField(stackExpirationPolicyProp);
            
            Header("Granted Abilities");
            EditorGUILayout.PropertyField(grantedAbilitiesProp);

            Header("Components");
            EditorGUILayout.PropertyField(gameplayEffectComponentsProp);
            
            Header("Display");
            EditorGUILayout.PropertyField(gameplayCuesProp);
            EditorGUILayout.PropertyField(requireModifierSuccessToTriggerCuesProp);
            EditorGUILayout.PropertyField(suppressStackingCuesProp);
            EditorGUILayout.PropertyField(uiDataProp);

            
            serializedObject.ApplyModifiedProperties();
        }

        private static void Header(string header)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField(new GUIContent(header), EditorStyles.boldLabel);
        }
    }
}