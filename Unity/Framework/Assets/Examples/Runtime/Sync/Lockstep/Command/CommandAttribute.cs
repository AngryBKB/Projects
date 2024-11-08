using System;

namespace Examples.Lockstep
{
    public class CommandAttribute : Attribute
    {
        public readonly ushort code;

        public CommandAttribute(ushort code)
        {
            this.code = code;
        }
    }
}