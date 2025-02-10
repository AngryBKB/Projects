using System;

namespace Examples
{
    public abstract class MessageBaseAttribute : Attribute
    {
        public ushort code;
    }

    [AttributeUsage(AttributeTargets.Class)]
    public class MessageAttribute : MessageBaseAttribute
    {
        
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class MessageHandlerAttribute : MessageBaseAttribute
    {
        
    }
}