using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Framework.GameplayAbilities.Editor
{
    [CustomPropertyDrawer(typeof(GameplayAttribute))]
    public class GameplayAttributeDrawer : PropertyDrawer
    {
        private static readonly GameplayAttributeShowInfo[] showInfos;
        private static readonly string[] showNames;

        static GameplayAttributeDrawer()
        {
            var list = new List<GameplayAttributeShowInfo>(16);
            var attributeSetType = typeof(AttributeSet);
            var gameplayAttributeDefinitionType = typeof(GameplayAttributeDefinition);
            var hideGameplayAttributeAttributeType = typeof(HideGameplayAttributeAttribute);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes();
                foreach (var type in types)
                {
                    if (type.IsInterface || type != attributeSetType && !type.IsSubclassOf(attributeSetType))
                    {
                        continue;
                    }
                    
                    var fields = type.GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly);
                    foreach (var field in fields)
                    {
                        if (field.FieldType != gameplayAttributeDefinitionType)
                        {
                            continue;
                        }

                        var hide = false;
                        foreach (var attribute in field.CustomAttributes)
                        {
                            if (attribute.AttributeType == hideGameplayAttributeAttributeType)
                            {
                                hide = true;
                                break;
                            }
                        }

                        if (hide)
                        {
                            continue;
                        }
                        
                        var info = new GameplayAttributeShowInfo();
                        info.attributeSetClass = type.FullName;
                        info.attribute = field.Name;
                        info.UseSimpleName();
                        var useIdentifierName = false;

                        var count = list.Count;
                        for (var i = 0; i < count; i++)
                        {
                            var l = list[i];
                            if (string.Equals(l.showName, info.showName, StringComparison.CurrentCulture))
                            {
                                useIdentifierName = true;
                                l.UseIdentifierName();
                                list[i] = l;
                            }
                        }

                        if (useIdentifierName)
                        {
                            info.UseIdentifierName();
                        }
                                
                        list.Add(info);
                    }
                }
            }

            list.Sort((a, b) =>
            {
                var result = string.Compare(a.attributeSetClass, b.attributeSetClass, StringComparison.CurrentCulture);
                if (result != 0)
                {
                    return result;
                }

                return string.Compare(a.attribute, b.attribute, StringComparison.CurrentCulture);
            });

            showInfos = new GameplayAttributeShowInfo[list.Count + 1];
            showInfos[0] = new GameplayAttributeShowInfo() {showName = "None"};

            list.CopyTo(0, showInfos, 1, list.Count);

            showNames = new string[showInfos.Length];
            for (var i = 0; i < showNames.Length; i++)
            {
                showNames[i] = showInfos[i].showName;
            }
        }
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var attributeSetClassProp = property.FindPropertyRelative("attributeSetClass");
            var attributeProp = property.FindPropertyRelative("attribute");
            
            position = EditorGUI.PrefixLabel(position, label);
            using var _ = new EditorGUI.IndentLevelScope(-EditorGUI.indentLevel);

            var index = 0;
            var attributeSetClassValue = attributeSetClassProp.stringValue;
            var attributeValue = attributeProp.stringValue;
            if (!string.IsNullOrEmpty(attributeSetClassValue) && !string.IsNullOrEmpty(attributeValue))
            {
                var count = showInfos.Length;
                for (var i = 0; i < count; i++)
                {
                    var info = showInfos[i];
                    if (info.attributeSetClass == attributeSetClassValue && info.attribute == attributeValue)
                    {
                        index = i;
                        break;
                    }
                }
            }

            EditorGUI.BeginChangeCheck();
            index = EditorGUI.Popup(position, index, showNames);
            if (EditorGUI.EndChangeCheck())
            {
                if (index == 0)
                {
                    attributeSetClassProp.stringValue = "";
                    attributeProp.stringValue = "";
                }
                else
                {
                    var showInfo = showInfos[index];
                    attributeSetClassProp.stringValue = showInfo.attributeSetClass;
                    attributeProp.stringValue = showInfo.attribute;
                }
            }
        }
    }

    public struct GameplayAttributeShowInfo
    {
        public string attributeSetClass;
        public string attribute;
        public string showName;

        public void UseSimpleName()
        {
            string temp;
            
            var index = attributeSetClass.LastIndexOf('.');
            if (index >= 0)
            {
                temp = attributeSetClass.Substring(index + 1, attributeSetClass.Length - 1 - index);
            }
            else
            {
                temp = attributeSetClass;
            }
            
            showName = string.Format("{0}.{1}", temp, attribute);
        }

        public void UseIdentifierName()
        {
            showName = string.Format("{0}.{1}", attributeSetClass, attribute);
        }
    }
}