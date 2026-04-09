using System;

namespace Framework.Core.Game
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class CustomUIOperationAttribute : Attribute
    {
        public int id;
    }
}