using System;
using UnityEditor;
using UnityEngine;

namespace Framework.GameplayAbilities.Editor
{
    [CustomPropertyDrawer(typeof(GameplayEffectModifierMagnitude))]
    public class GameplayEffectModifierMagnitudeDrawer : PropertyDrawer
    {
        private bool foldout;
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            position.height = 18;
            EditorGUI.LabelField(position, label);

            foldout = EditorGUI.Foldout(position, foldout, "", true, EditorStyles.foldout);
            if (foldout)
            {
                EditorGUI.indentLevel += 1;
                position = new Rect(position.x, position.y + position.height, position.width, position.height);
                var typeProp = property.FindPropertyRelative("magnitudeCalculationType");
                var type = (GameplayEffectMagnitudeCalculation) typeProp.enumValueIndex;
                EditorGUI.PropertyField(position, typeProp);
                
                position.y += position.height;
                switch (type)
                {
                    case GameplayEffectMagnitudeCalculation.ScalableFloat:
                    {
                        var scalableMagnitudeProp = property.FindPropertyRelative("scalableMagnitude");
                        EditorGUI.PropertyField(position, scalableMagnitudeProp, true);
                    }
                        break;
                    case GameplayEffectMagnitudeCalculation.AttributeBased:
                    {
                        var attributeBasedMagnitudeProp = property.FindPropertyRelative("attributeBasedMagnitude");
                        EditorGUI.PropertyField(position, attributeBasedMagnitudeProp, true);
                    }
                        break;
                    case GameplayEffectMagnitudeCalculation.CustomCalculationClass:
                    {
                        var customCalculationBasedMagnitudeProp = property.FindPropertyRelative("customCalculationBasedMagnitude");
                        EditorGUI.PropertyField(position, customCalculationBasedMagnitudeProp, true);
                    }
                        break;
                    case GameplayEffectMagnitudeCalculation.SetByCaller:
                    {
                        var setByCallerMagnitudeProp = property.FindPropertyRelative("setByCallerMagnitude");
                        EditorGUI.PropertyField(position, setByCallerMagnitudeProp, true);
                    }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                
                EditorGUI.indentLevel -= 1;
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var height = base.GetPropertyHeight(property, label);
            if (foldout)
            {
                var typeProp = property.FindPropertyRelative("magnitudeCalculationType");
                height += EditorGUI.GetPropertyHeight(typeProp, true);

                var type = (GameplayEffectMagnitudeCalculation) typeProp.enumValueIndex;
                switch (type)
                {
                    case GameplayEffectMagnitudeCalculation.ScalableFloat:
                    {
                        var scalableMagnitudeProp = property.FindPropertyRelative("scalableMagnitude");
                        height += EditorGUI.GetPropertyHeight(scalableMagnitudeProp, true);
                    }
                        break;
                    case GameplayEffectMagnitudeCalculation.AttributeBased:
                    {
                        var attributeBasedMagnitudeProp = property.FindPropertyRelative("attributeBasedMagnitude");
                        height += EditorGUI.GetPropertyHeight(attributeBasedMagnitudeProp, true);
                    }
                        break;
                    case GameplayEffectMagnitudeCalculation.CustomCalculationClass:
                    {
                        var customCalculationBasedMagnitudeProp = property.FindPropertyRelative("customCalculationBasedMagnitude");
                        height += EditorGUI.GetPropertyHeight(customCalculationBasedMagnitudeProp, true);
                    }
                        break;
                    case GameplayEffectMagnitudeCalculation.SetByCaller:
                    {
                        var setByCallerMagnitudeProp = property.FindPropertyRelative("setByCallerMagnitude");
                        height += EditorGUI.GetPropertyHeight(setByCallerMagnitudeProp, true);
                    }
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
            
            return height;
        }
    }
}