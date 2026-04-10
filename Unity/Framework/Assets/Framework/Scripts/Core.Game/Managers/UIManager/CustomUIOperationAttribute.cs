using System;

namespace Framework.Core.Game
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
    public class CustomUIOperationAttribute : Attribute
    {
        public int id;
    }
}