using System;
using System.Collections.Generic;

namespace Examples.Lockstep
{
    public static class CommandTypeHelper
    {
        //il post will make this `private`
        internal static Dictionary<ushort, Type> codeTypes;
        internal static Dictionary<Type, ushort> typeCodes;
        
        public static void Init()
        {
            
        }

        public static ushort GetCode(Type type)
        {
            if (typeCodes.TryGetValue(type, out var code))
            {
                return code;
            }

            return 0;
        }

        public static Type GetType(ushort code)
        {
            if (codeTypes.TryGetValue(code, out var type))
            {
                return type;
            }
            
            return null;
        }
    }
}