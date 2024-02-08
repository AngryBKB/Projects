using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace Framework.GameplayAbilities.Editor
{
    [CustomEditor(typeof(AttributeSet))]
    public class AttributeSetInspector : UnityEditor.Editor
    {
        private AttributeSet attributeSet;

        private SerializedProperty attributesProp;
        private ReorderableList reorderableList;
        private string attributeName = "Attribute";

        private void OnEnable()
        {
            attributeSet = target as AttributeSet;
            attributesProp = serializedObject.FindProperty("attributes");
            reorderableList = new ReorderableList(serializedObject, attributesProp, false, true, false, true);
            reorderableList.multiSelect = false;
            reorderableList.drawElementCallback += DrawElement;
            reorderableList.drawHeaderCallback += rect =>
            {
                EditorGUI.LabelField(rect, new GUIContent("Attributes"));
            };
        }

        private void OnRemove(ReorderableList list)
        {
            
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            var rect1 = GUILayoutUtility.GetRect(0.0f, 20, GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Repaint)
            {
                ReorderableList.defaultBehaviours.headerBackground.Draw(rect1, false, false, false, false);
            }

            EditorGUI.LabelField(new Rect(rect1.x + 5, rect1.y, rect1.width - 5, rect1.height), new GUIContent("Attributes"));

            var rect2 = GUILayoutUtility.GetRect(10f, attributeSet.attributes.Length * 18, GUILayout.ExpandWidth(true));
            if (Event.current.type == EventType.Repaint)
            {
                ReorderableList.defaultBehaviours.boxBackground.Draw(rect2, false, false, false, false);
            }
            
            var attributes = attributeSet.attributes;
            rect2 = new Rect(rect2.x + 10, rect2.y, rect2.width - 10, 18);
            for (var i = 0; i < attributes.Length; i++)
            {
                EditorGUI.LabelField(rect2, attributes[i].name);
                rect2.y += rect2.height;
            }
            
            //reorderableList.DoLayoutList();
            // var attributes = attributeSet.attributes;
            // for (var i = 0; i < attributes.Length; i++)
            // {
            //     //EditorGUILayout.ObjectField(new GUIContent(""), attributes[i], typeof(GameplayAbility), false);
            //     EditorGUILayout.LabelField(attributes[i].name);
            // }

            EditorGUILayout.Space();
            EditorGUILayout.BeginHorizontal();
            attributeName = GUILayout.TextField(attributeName);
            
            if (GUILayout.Button("Create Attribute"))
            {
                EditorApplication.delayCall += CreateAttribute;
            }
            
            EditorGUILayout.EndHorizontal();

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawElement(Rect rect, int index, bool isActive, bool isFocused)
        {
            var element = attributesProp.GetArrayElementAtIndex(index);
            EditorGUI.PropertyField(rect, element);
        }
        
        private void CreateAttribute()
        {
            foreach (var attr in attributeSet.attributes)
            {
                if (attr.name == attributeName)
                {
                    return;
                }
            }
            
            var attribute = CreateInstance<GameplayAttribute>();
            attribute.name = attributeName;
            attribute.SetAttributeSet(attributeSet);
            EditorUtility.SetDirty(attribute);

            ArrayUtility.Add(ref attributeSet.attributes, attribute);
            AssetDatabase.AddObjectToAsset(attribute, target);
                
            EditorUtility.SetDirty(target);
            AssetDatabase.SaveAssetIfDirty(target);
                
            AssetDatabase.Refresh();
                
        }
    }
}