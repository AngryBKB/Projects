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
                var source = abilitySpec.source;
                if (source is Object sourceObj)
                {
                    EditorGUILayout.ObjectField(new GUIContent("Source"), sourceObj, typeof(Object), false);
                }
                else if (source != null)
                {
                    //EditorGUILayout.ObjectField(new GUIContent("Source"), sourceObj, typeof(Object), false);
                    EditorGUILayout.LabelField(source.ToString());
                }
                
                GUI.enabled = true;
            
                GUILayout.Label($"Level:{abilitySpec.level} ActiveCount:{abilitySpec.activeCount} ActivateOnce:{abilitySpec.activateOnce} AbilityInstanceCount:{abilitySpec.GetAbilityInstanceCount()} PendingRemove:{abilitySpec.isPendingRemove}, RemoveAfterActivation:{abilitySpec.removeAfterActivation}");

                if (abilitySpec.GetGameplayEffectHandle().isValid)
                {
                    builder.Clear();
                    builder.Append("GameplayEffect:");
                    builder.Append(abilitySpec.GetGameplayEffectHandle().handle);
                    GUILayout.Label(builder.ToString());
                }
                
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
                var spec = effect.spec;
                GUI.enabled = false;
                EditorGUILayout.ObjectField(new GUIContent("Effect"), spec.GetGameplayEffect(), typeof(GameplayAbility), false);
                GUI.enabled = true;
                
                GUILayout.Label($"IsInhibited:{effect.isInhibited} PendingRemove:{effect.isPendingRemove}");

                GUILayout.Label($"Level:{spec.GetLevel()} stackCount:{spec.GetStackCount()} duration:{spec.GetDuration():F} LeftDuration:{effect.GetDurationRemaining():F} Period:{spec.GetPeriod():F} LeftPeriod:{effect.GetPeriodRemaining():F} ChanceToApplyToTarget:{spec.GetChanceToApplyToTarget()}");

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
            abilitySystemComponent.GetOwnedGameplayTagCountContainer().ToString(builder);
            GUILayout.Label(builder.ToString());
            
            EditorGUILayout.Space();
            builder.Clear();
            builder.Append("BlockAbilityTags:");
            abilitySystemComponent.GetBlockAbilityTags().ToString(builder);
            GUILayout.Label(builder.ToString());
            
            EditorGUILayout.Space();
            builder.Clear();
            builder.Append("ImmunityEffectTags:");
            abilitySystemComponent.GetImmunityEffectTags().ToString(builder);
            GUILayout.Label(builder.ToString());

            EditorGUILayout.Space();
            GUILayout.Label("Attributes:");

            var attributeSets = abilitySystemComponent.GetAttributeSets();
            foreach (var attributeSet in attributeSets)
            {
               var datas =  attributeSet.GetGameplayAttributeDatas();
               if (datas.Count > 0)
               {
                   foreach (var data in datas)
                   {
                       builder.Clear();
                       builder.Append(data.Key);
                       builder.Append(" BaseValue:");
                       builder.Append(data.Value.GetBaseValue());
                       builder.Append(" CurrentValue:");
                       builder.Append(data.Value.GetCurrentValue());
                       EditorGUILayout.LabelField(builder.ToString());
                   }
                   
                   EditorGUILayout.Space();
               }
            }

            GUILayout.EndScrollView();
        }

        private void OnSelectionChange()
        {
            var selectGo = Selection.activeGameObject;
            if (selectGo != null && !EditorUtility.IsPersistent(selectGo))
            {
                var target = selectGo.GetComponent<AbilitySystemComponent>();
                if (target != null)
                {
                    abilitySystemComponent = target;
                }
            }
        
            Repaint();
        }

        private void OnDestroy()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        }
    }
}


