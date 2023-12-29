using System;
using UnityEngine;

namespace Framework.Core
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