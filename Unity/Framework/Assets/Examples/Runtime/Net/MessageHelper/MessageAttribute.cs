using System;

namespace Examples
{
    public abstract class MessageBaseAttribute : Attribute
    {
        public readonly ushort code;
        public readonly Type type;

        public enum Type
        {
            Message,
            Handler,
        }

        public MessageBaseAttribute(ushort code, Type type)
        {
            this.code = code;
            this.type = type;
        }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public class MessageAttribute : MessageBaseAttribute
    {
        public MessageAttribute(ushort code) : base(code, Type.Message)
        {
            
        }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public class MessageHandlerAttribute : MessageBaseAttribute
    {
        public MessageHandlerAttribute(ushort code) : base(code, Type.Handler)
        {
            
        }
    }
}