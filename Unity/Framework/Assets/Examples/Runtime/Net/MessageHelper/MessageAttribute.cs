using System;

namespace Examples
{
    public abstract class CodeAttribute : Attribute
    {
        public ushort code;
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public sealed class MessageAttribute : CodeAttribute
    {
        
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
    public sealed class MessageHandlerAttribute : CodeAttribute
    {
        
    }
}