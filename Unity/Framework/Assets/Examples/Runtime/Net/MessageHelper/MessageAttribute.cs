using System;

namespace Examples
{
    public abstract class CodeAttribute : Attribute
    {
        public ushort code;
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    public class MessageAttribute : CodeAttribute
    {
        
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
    public class MessageHandlerAttribute : CodeAttribute
    {
        
    }
}