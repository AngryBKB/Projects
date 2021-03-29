using System;

namespace Framework.Battle
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class ModifierLinkAttribute : Attribute
    {
        public int id { get; }
        public Type type { get; }
        
        public ModifierLinkAttribute(int id, Type type)
        {
            this.id = id;
            this.type = type;
        }
    }
}