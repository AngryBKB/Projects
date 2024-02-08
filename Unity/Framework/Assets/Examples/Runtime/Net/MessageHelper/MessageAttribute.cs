using System;

namespace Examples
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
    public class MessageAttribute : Attribute
    {
        public readonly ushort code;
        public readonly Type type;

        public enum Type
        {
            Message,
            Handler,
        }

        public MessageAttribute(ushort code, Type type = Type.Message)
        {
            this.code = code;
            this.type = type;
        }
    }
}