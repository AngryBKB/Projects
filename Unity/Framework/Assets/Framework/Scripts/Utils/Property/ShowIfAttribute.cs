using System;
using UnityEngine;

namespace Framework.Property
{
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
            Greate = 4
        }

        public ShowIfAttribute()
        {
            
        }
    }
}