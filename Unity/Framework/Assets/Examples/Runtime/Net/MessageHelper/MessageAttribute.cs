using System;

namespace Examples
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class MessageAttribute : Attribute
    {
        public readonly ushort code;
        public readonly ushort type;

        public MessageAttribute(ushort code, ushort type = 0)
        {
            this.code = code;
            this.type = type;
        }
    }
}