using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Framework.GameplayTags.Editor
{
    [CustomPropertyDrawer(typeof(GameplayTagContainer))]
    public class GameplayTagContainerDrawer : PropertyDrawer
    {
        private bool foldout;
        
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var height = base.GetPropertyHeight(property, label);
            if (foldout)
            {
                var tagsProp = property.FindPropertyRelative("gameplayTags");
                var count = tagsProp.arraySize;
                if (count > 1)
                {
                    return height + (count - 1) * 16;
                }
            }
            
            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            position = EditorGUI.PrefixLabel(position, label);
            
            var tagsProp = property.FindPropertyRelative("gameplayTags");
            var count = tagsProp.arraySize;

            if (count == 0)
            {
                GUI.Label(position, "no tag");
            }
            else
            {
                using var _ = new EditorGUI.IndentLevelScope(-EditorGUI.indentLevel);

                var r = position;
                if (!EditorGUIUtility.hierarchyMode)
                {
                    var num = EditorStyles.foldout.padding.left - EditorStyles.label.padding.left;
                    r.xMin -= num;
                }
                
                foldout = EditorGUI.Foldout(new Rect(r.x, r.y, r.width * 0.5f, 18), foldout, "", !foldout, EditorStyles.foldout);
                if (foldout)
                {
                    var rect = position;
                    rect.height = 18;
                    for (var i = 0; i < count; i++)
                    {
                        if (GUI.Button(new Rect(rect.x, rect.y, 24, 16), new GUIContent("X", "delete tag")))
                        {
                            tagsProp.DeleteArrayElementAtIndex(i);
                            break;
                        }
                        
                        var prop = tagsProp.GetArrayElementAtIndex(i);
                        var tagName = prop.FindPropertyRelative("tagName").stringValue;
                        var style = new GUIStyle(EditorStyles.label);
                        if (!GameplayTagsManager.Instance.CheckIsValid(tagName))
                        {
                            style.normal.textColor = Color.red;
                        }

                        // var labelRect = rect;
                        // labelRect.x += 24;
                        // labelRect.width -= labelRect.width * 0.5f + 24;
                        GUI.Label(new Rect(rect.x + 24, rect.y, rect.width - rect.width * 0.5f - 24, rect.height), tagName, style);
                        
                        rect.y += 16;
                        rect.height = 16;
                    }
                }
                else
                {
                    var style = new GUIStyle(EditorStyles.label);

                    var prop = tagsProp.GetArrayElementAtIndex(0);
                    var tagName = prop.FindPropertyRelative("tagName").stringValue;
                    var showName = tagName;
                    if (count > 1)
                    {
                        showName += "...";
                    }
                    
                    if (!GameplayTagsManager.Instance.CheckIsValid(tagName))
                    {
                        style.normal.textColor = Color.red;
                    }
                    else
                    {
                        for (var i = 1; i < count; i++)
                        {
                            prop = tagsProp.GetArrayElementAtIndex(i);
                            tagName = prop.FindPropertyRelative("tagName").stringValue;
                            if (!GameplayTagsManager.Instance.CheckIsValid(tagName))
                            {
                                style.normal.textColor = Color.red;
                                break;
                            }
                        }
                    }

                    GUI.Label(position, showName, style);
                }
            }

            position.x += position.width * 0.5f;
            position.width *= 0.25f;
            position.height = 18;

            if (GUI.Button(position, "Edit"))
            {
                List<string> selection = null;
                if (count > 0)
                {
                    selection = new List<string>();
                    for (var i = 0; i < count; i++)
                    {
                        var prop = tagsProp.GetArrayElementAtIndex(i);
                        var name = prop.FindPropertyRelative("tagName").stringValue;
                        selection.Add(name);
                    }
                }
                
                var rect = new Rect(position.x, position.y + 16, 0, 0);
                rect.position = GUIUtility.GUIToScreenPoint(rect.position);
                
                var view = GameplayTagAssetView.Open(rect, true, true, true);
                
                if (fieldInfo.GetCustomAttribute(typeof(GameplayTagFilterAttribute)) is GameplayTagFilterAttribute attr)
                {
                    view.SetFilter(attr.filter);
                }
                
                view.SetSelections(selection);
            
                view.assetView.onConfirmSelection += selections =>
                {
                    tagsProp.ClearArray();

                    var gameplayTags = new List<GameplayTag>();
                    foreach (var s in selections)
                    {
                        gameplayTags.Add(new GameplayTag(s));
                    }

                    if (gameplayTags.Count > 0)
                    {
                        var tagContainer = GameplayTagContainer.CreateFromArray(gameplayTags);
                        tagContainer.Sort();

                        var tags = tagContainer.GetGameplayTags();
                        count = tags.Count;
                        tagsProp.arraySize = count;
                        for (var i = 0; i < count; i++)
                        {
                            var prop = tagsProp.GetArrayElementAtIndex(i);
                            prop.FindPropertyRelative("tagName").stringValue = tags[i].TagName;
                        }
                    
                        var parentTagsProp = property.FindPropertyRelative("parentTags");
                        parentTagsProp.ClearArray();

                        tags = tagContainer.GetParentGameplayTags();
                        if (tags != null && tags.Count > 0)
                        {
                            count = tags.Count;
                            parentTagsProp.arraySize = count;
                            for (var i = 0; i < count; i++)
                            {
                                var prop = parentTagsProp.GetArrayElementAtIndex(i);
                                prop.FindPropertyRelative("tagName").stringValue = tags[i].TagName;
                            }
                        }
                        else
                        {
                            parentTagsProp.ClearArray();
                        }
                    }
                    else
                    {
                        tagsProp.ClearArray();
                        var parentTagsProp = property.FindPropertyRelative("parentTags");
                        parentTagsProp.ClearArray();
                    }

                    property.FindPropertyRelative("isOrdered").boolValue = true;
                    property.serializedObject.ApplyModifiedProperties();
                    
                    view.Close();
                };
            }

            position.x += position.width;
            if (GUI.Button(position, "Clear All"))
            {
                tagsProp.ClearArray();

                var parentTagsProp = property.FindPropertyRelative("parentTags");
                parentTagsProp.ClearArray();
                
                property.FindPropertyRelative("isOrdered").boolValue = true;

                property.serializedObject.ApplyModifiedProperties();
            }
        }
    }
}