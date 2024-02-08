using System;
using UnityEngine;

namespace Framework.Property
{
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class IndentAttribute : PropertyAttribute
    {
        public int level;

        public IndentAttribute()
        {
            
        }
    }
}