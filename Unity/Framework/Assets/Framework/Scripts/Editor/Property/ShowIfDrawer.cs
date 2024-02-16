using System.Collections;
using System.Reflection;
using Framework.Property;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer
    {
        private bool CanShow(SerializedProperty property)
        {
            //return true;
            // object obj = property.serializedObject.targetObject;
            //
            // const BindingFlags invokeAttr = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField | BindingFlags.GetProperty | BindingFlags.InvokeMethod;
            // var paths = property.propertyPath.Split('.');
            // for (var i = 0; i < paths.Length - 1; i++)
            // {
            //     obj = obj.GetType().InvokeMember(paths[i], invokeAttr, null, obj, null);
            // }
            //
            // var showIfAttribute = (ShowIfAttribute)attribute;
            // obj = obj.GetType().InvokeMember(showIfAttribute.field, invokeAttr, null, obj, null);
            // var method = showIfAttribute.method;
            // var result = Comparer.Default.Compare(obj, showIfAttribute.value);
            //
            // if ((method & ShowIfAttribute.CompareMethod.Less) != 0 && result == -1)
            // {
            //     return true;
            // }
            //
            // if ((method & ShowIfAttribute.CompareMethod.Equal) != 0 && result == 0)
            // {
            //     return true;
            // }
            //
            // if ((method & ShowIfAttribute.CompareMethod.Greate) != 0 && result == 1)
            // {
            //     return true;
            // }
            //
            // return false;
            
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
                EditorGUI.PropertyField(position, property, label, true);
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (CanShow(property))
            {
                return EditorGUI.GetPropertyHeight(property, true);
            }
            
            return 0;
        }
    }
}