using System.Globalization;
using Framework.Pool;
using UnityEditor;
using UnityEngine;

namespace Framework.GameplayAbilities.Editor
{
    [CustomPropertyDrawer(typeof(ScalableFloat))]
    public class ScalableDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            position.height = 18;
            position = EditorGUI.PrefixLabel(position, label);
            using (new EditorGUI.IndentLevelScope(-EditorGUI.indentLevel))
            {
                var valueProp = property.FindPropertyRelative("value");

                var rect = new Rect(position.x, position.y, position.width * 0.5f, position.height);
                EditorGUI.BeginChangeCheck();
                var tempValue = EditorGUI.FloatField(rect, valueProp.floatValue);
                if (EditorGUI.EndChangeCheck())
                {
                    valueProp.floatValue = tempValue;
                }

                var curveTableHandleProp = property.FindPropertyRelative("curveTable");
                var curveTableProp = curveTableHandleProp.FindPropertyRelative("curveTable");

                rect.x += rect.width;
                EditorGUI.BeginChangeCheck();
                var tempObject = EditorGUI.ObjectField(rect, curveTableProp.objectReferenceValue, typeof(CurveTable), false);
                if (EditorGUI.EndChangeCheck())
                {
                    curveTableProp.objectReferenceValue = tempObject;
                }

                if (curveTableProp.objectReferenceValue is CurveTable curveTable && curveTable != null)
                {
                    position.y += 19;

                    var names = ListPool<string>.Get();
                    names.Add("None");

                    curveTable.GetNames(names);
                    
                    
                    var nameProp = curveTableHandleProp.FindPropertyRelative("curveRow");
                    var index = names.IndexOf(nameProp.stringValue);
                    if (index < 0)
                    {
                        index = 0;
                    }

                    rect = new Rect(position.x, position.y, position.width * 0.5f, position.height);
                    
                    EditorGUI.BeginChangeCheck();
                    index = EditorGUI.Popup(rect, index, names.ToArray());
                    if (EditorGUI.EndChangeCheck())
                    {
                        nameProp.stringValue = names[index];
                    }
                    
                    if (index > 0)
                    {
                        var maxLevel = curveTable.GetMaxLevel(names[index]);
                        if (maxLevel > 0)
                        {
                            rect.x += rect.width;

                            var previewLevelProp = curveTableHandleProp.FindPropertyRelative("previewLevel");
                            if (previewLevelProp != null)
                            {
                                var previewLevel = previewLevelProp.intValue;
                            
                                var value = curveTable.GetValueAtLevel(names[index], previewLevel) * valueProp.floatValue;
                                GUI.Label(new Rect(rect.x, rect.y, rect.width * 0.2f, rect.height), value.ToString(CultureInfo.CurrentCulture));

                                previewLevel = Mathf.Clamp(previewLevel, 1, maxLevel);
                            
                                EditorGUI.BeginChangeCheck();
                                previewLevel = EditorGUI.IntSlider(new Rect(rect.x + rect.width * 0.2f, rect.y, rect.width * 0.8f, rect.height), previewLevel, 1, maxLevel);
                                if (EditorGUI.EndChangeCheck())
                                {
                                    previewLevelProp.intValue = previewLevel;
                                }         
                            }
                        }
                    }
                    
                    ListPool<string>.Release(names);
                }
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var curveTableProp = property.FindPropertyRelative("curveTable");

            var curveTable = curveTableProp.FindPropertyRelative("curveTable").objectReferenceValue as CurveTable;
            if (curveTable != null)
            {
                return 18 + 1 + 18;
            }

            return 18;
        }
    }
}