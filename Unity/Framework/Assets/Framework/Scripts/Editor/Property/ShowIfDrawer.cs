using System.Collections;
using System.Reflection;
using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer
    {
        private bool CanShow(SerializedProperty property)
        {
            var showIfAttribute = (ShowIfAttribute)attribute;
            var obj = property.serializedObject.targetObject;
            const BindingFlags invokeAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.GetProperty | BindingFlags.InvokeMethod;
            var value = obj.GetType().InvokeMember(showIfAttribute.field, invokeAttr, null, obj, null);
            var method = showIfAttribute.method;
            var result = Comparer.Default.Compare(value, showIfAttribute.value);
            
            if ((method & ShowIfAttribute.CompareMethod.Less) != 0 && result == -1)
            {
                return true;
            }
            
            if ((method & ShowIfAttribute.CompareMethod.Equal) != 0 && result == 0)
            {
                return true;
            }
            
            if ((method & ShowIfAttribute.CompareMethod.Greate) != 0 && result == 1)
            {
                return true;
            }
            
            return false;
        }
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (CanShow(property))
            {
                EditorGUI.PropertyField(position, property, label);
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (CanShow(property))
            {
                return base.GetPropertyHeight(property, label);
            }
            
            return 0;
        }
    }
}