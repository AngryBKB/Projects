using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.GameplayAbilities.Editor
{
    [CustomPropertyDrawer(typeof(GameplayCueNotifyMap))]
    public class GameplayCueNotifyMapDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            position.height = 18;

            using var _ = new EditorGUI.IndentLevelScope(-EditorGUI.indentLevel);
            EditorGUI.LabelField(position, label);
            
            var tagPorp = property.FindPropertyRelative("gameplayCueTag");
            
            position.y += 18 + 1;
            EditorGUI.PropertyField(position, tagPorp);
            
            var notifyPathPorp = property.FindPropertyRelative("gameplayCueNotifyPath");

            position.y += 18 + 1;
            
            GUI.enabled = false;
            EditorGUI.PropertyField(position, notifyPathPorp);
            GUI.enabled = true;

            if (property.serializedObject.targetObject is GameplayCueNotifyMaps maps)
            {
                var path = string.Format("{0}{1}", maps.entryPath, notifyPathPorp.stringValue);
                var asset = AssetDatabase.LoadMainAssetAtPath(path);
                
                position.y += 18 + 1;

                EditorGUI.BeginChangeCheck();
                asset = EditorGUI.ObjectField(position, new GUIContent("Gameplay Cue Notify"), asset, typeof(Object), false);
                if (EditorGUI.EndChangeCheck())
                {
                    if (asset == null)
                    {
                        notifyPathPorp.stringValue = "";
                    }
                    else
                    {
                        path = AssetDatabase.GetAssetPath(asset);
                        if (!string.IsNullOrEmpty(maps.entryPath) && path.StartsWith(maps.entryPath, StringComparison.CurrentCulture))
                        {
                            path = path.Substring(maps.entryPath.Length);
                        }

                        notifyPathPorp.stringValue = path;
                    }
                }
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, true) + 18;
        }
    }
}