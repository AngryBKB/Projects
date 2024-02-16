using System;
using System.Diagnostics;
using UnityEngine;

namespace Framework.Property
{
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class IndentAttribute : PropertyAttribute
    {
        public int level;

        public IndentAttribute()
        {
            
        }
    }
}