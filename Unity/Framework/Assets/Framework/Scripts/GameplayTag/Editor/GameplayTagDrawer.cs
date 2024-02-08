using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Framework.GameplayTags.Editor
{
    [CustomPropertyDrawer(typeof(GameplayTag))]
    public class GameplayTagDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            position = EditorGUI.PrefixLabel(position, label);
            
            var tagNameProp = property.FindPropertyRelative("tagName");
            var tagName = tagNameProp.stringValue;
            var showName = tagName;
            var style = new GUIStyle(EditorStyles.label);
            if (string.IsNullOrEmpty(showName))
            {
                showName = "no tag";
            }
            else if (!GameplayTagsManager.Instance.CheckIsValid(tagName))
            {
                style.normal.textColor = Color.red;
            }

            EditorGUI.LabelField(position, showName, style);

            position.x += position.width * 0.5f;
            position.width *= 0.25f;

            if (GUI.Button(position, "Edit"))
            {
                List<string> selection = null;
                if (!string.IsNullOrEmpty(tagName))
                {
                    selection = new List<string> { tagName };
                }
                
                var rect = new Rect(position.x, position.y + 16, 0, 0);
                rect.position = GUIUtility.GUIToScreenPoint(rect.position);

                var view = GameplayTagAssetView.Open(rect, true, false, true);

                if (fieldInfo.GetCustomAttribute(typeof(GameplayTagFilterAttribute)) is GameplayTagFilterAttribute attr)
                {
                    view.SetFilter(attr.filter);
                }
                
                view.SetSelections(selection);

                view.assetView.onConfirmSelection += selections =>
                {
                    tagNameProp.stringValue = selections.FirstOrDefault();
                    property.serializedObject.ApplyModifiedProperties();
                    view.Close();
                };
            }

            position.x += position.width;
            if (GUI.Button(position, "Clear"))
            {
                tagNameProp.stringValue = "";
                property.serializedObject.ApplyModifiedProperties();
            }
        }
    }
}