using System.Text;
using UnityEditor;
using UnityEngine;

namespace Framework.GameplayAbilities.Editor
{
    public class AbilityWindow : EditorWindow
    {
        private AbilitySystemComponent abilitySystemComponent;
        private readonly StringBuilder builder = new StringBuilder(1024);
        private Vector2 scrPos;

        [MenuItem("GameplayAbilities/Debug/AbilityWindow")]
        public static void OpenWindow()
        {
            GetWindow(typeof(AbilityWindow));
        }

        private void OnEnable()
        {
            titleContent = new GUIContent("Ability Window");
            OnSelectionChange();

            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            autoRepaintOnSceneChange = true;
        }

        private void OnPlayModeStateChanged(PlayModeStateChange playModeStateChange)
        {
            OnSelectionChange();
            Repaint();
        }

        private void OnGUI()
        {
            if (!Application.isPlaying)
            {
                return;
            }
            
            if (abilitySystemComponent == null)
            {
                GUILayout.Label("Select AbilitySystemComponent to show more info!");
                return;
            }
            
            scrPos = GUILayout.BeginScrollView(scrPos, GUILayout.Width(position.width), GUILayout.Height(position.height));
        
            GUILayout.Label("Abilities");
            var abilities = abilitySystemComponent.GetActivatableAbilities();
            foreach (var abilitySpec in abilities)
            {
                GUI.enabled = false;
                EditorGUILayout.ObjectField(new GUIContent("Ability"), abilitySpec.ability, typeof(GameplayAbility), false);
                EditorGUILayout.ObjectField(new GUIContent("Source"), abilitySpec.source, typeof(Actor), false);
                GUI.enabled = true;
            
                GUILayout.Label($"Level:{abilitySpec.level} ActiveCount:{abilitySpec.activeCount} ActivateOnce:{abilitySpec.activateOnce} AbilityInstanceCount:{abilitySpec.GetAbilityInstanceCount()} PendingRemove:{abilitySpec.pendingRemove}, RemoveAfterActivation:{abilitySpec.removeAfterActivation}");
                
                builder.Clear();
                builder.Append("Cooldown:");
                builder.Append(abilitySystemComponent.GetGameplayAbilityCooldownRemaining(abilitySpec).ToString("F"));
                GUILayout.Label(builder.ToString());

                builder.Clear();
                builder.Append("DynamicAbilityTags:");
                abilitySpec.dynamicAbilityTags.ToString(builder);
                GUILayout.Label(builder.ToString());
                
                var setByCallerTagMagnitudes = abilitySpec.GetSetByCallerTagMagnitudes();

                builder.Clear();
                builder.Append("SetByCallerTagMagnitudes:");
                if (setByCallerTagMagnitudes == null)
                {
                    builder.Append("none");
                }
                else
                {
                    foreach (var tagMagnitude in setByCallerTagMagnitudes)
                    {
                        builder.Append(tagMagnitude.Key);
                        builder.Append(':');
                        builder.Append(tagMagnitude.Value);
                        builder.Append("   ");
                    }
                }
                
                GUILayout.Label(builder.ToString());
                
                EditorGUILayout.Space();
            }

            EditorGUILayout.Space();

            var effects = abilitySystemComponent.GetActiveGameplayEffects();
            foreach (var effect in effects)
            {
                GUI.enabled = false;
                EditorGUILayout.ObjectField(new GUIContent("Effect"), effect.spec.gameplayEffect, typeof(GameplayAbility), false);
                GUI.enabled = true;
                
                GUILayout.Label($"IsInhibited:{effect.isInhibited} PendingRemove:{effect.isPendingRemove}");

                var spec = effect.spec;
                GUILayout.Label($"Level:{spec.level} stackCount:{spec.stackCount} duration:{spec.GetDuration():F} LeftDuration:{spec.GetLeftDuration():F} Period:{spec.GetPeriod():F} LeftPeriod:{spec.GetLeftPeriod():F} ChanceToApplyToTarget:{spec.GetChanceToApplyToTarget()}");

                builder.Clear();
                builder.Append("CapturedSourceTags:");
                spec.capturedSourceTags.ToString(builder);
                GUILayout.Label(builder.ToString());
                
                builder.Clear();
                builder.Append("CapturedTargetTags:");
                spec.capturedTargetTags.ToString(builder);
                GUILayout.Label(builder.ToString());
                
                builder.Clear();
                builder.Append("DynamicGrantedTags:");
                spec.dynamicGrantedTags.ToString(builder);
                GUILayout.Label(builder.ToString());
                
                builder.Clear();
                builder.Append("DynamicAssetTags:");
                spec.dynamicAssetTags.ToString(builder);
                GUILayout.Label(builder.ToString());
            }

            EditorGUILayout.Space();

            builder.Clear();
            builder.Append("OwnedGameplayTags:");
            abilitySystemComponent.GetGetOwnedGameplayTagCountContainer().ToString(builder);
            GUILayout.Label(builder.ToString());

            
            EditorGUILayout.Space();

            builder.Clear();
            builder.Append("BlockAbilityTags:");
            abilitySystemComponent.GetBlockAbilityTags().ToString(builder);
            GUILayout.Label(builder.ToString());
            
            GUILayout.EndScrollView();
        }

        private void OnSelectionChange()
        {
            abilitySystemComponent = null;
        
            var selectGo = Selection.activeGameObject;
            if (selectGo != null)
            {
                abilitySystemComponent = selectGo.GetComponent<AbilitySystemComponent>();
            }
        
            Repaint();
        }

        private void OnDestroy()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        }
    }
}


