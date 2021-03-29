using System;

namespace Framework.Battle
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class AbilityLinkAttribute : Attribute
    {
        public int id { get; }
        public Type type { get; }
        
        public AbilityLinkAttribute(int id, Type type)
        {
            this.id = id;
            this.type = type;
        }
    }
}