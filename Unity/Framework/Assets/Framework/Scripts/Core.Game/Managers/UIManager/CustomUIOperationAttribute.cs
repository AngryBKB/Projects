using System;

namespace Framework.Core.Game
{
    [AttributeUsage(AttributeTargets.Method)]
    public class CustomUIOperationAttribute : Attribute
    {
        public int id;
    }
}