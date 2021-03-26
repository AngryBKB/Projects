using System;

namespace Framework.Battle
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class UnitLinkAttribute : Attribute
    {
        public int id { get; }
        public Type type { get; }
        
        public UnitLinkAttribute(int id, Type type)
        {
            this.id = id;
            this.type = type;
        }
    }
}