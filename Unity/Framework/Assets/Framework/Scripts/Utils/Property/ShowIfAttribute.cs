using System;
using System.Diagnostics;
using UnityEngine;

namespace Framework.Property
{
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class ShowIfAttribute : PropertyAttribute
    {
        public string field;
        public object value;
        public CompareMethod method = CompareMethod.Equal;

        [Flags]
        public enum CompareMethod
        {
            Less = 1,
            Equal = 2,
            Greater = 4
        }

        public ShowIfAttribute()
        {
            
        }
    }
}