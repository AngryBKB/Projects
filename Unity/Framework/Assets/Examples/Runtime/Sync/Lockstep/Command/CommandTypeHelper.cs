using System;
using System.Collections.Generic;

namespace Examples.Lockstep
{
    public static class CommandTypeHelper
    {
        private static readonly Dictionary<ushort, Type> codeTypes = new Dictionary<ushort, Type>();
        private static readonly Dictionary<Type, ushort> typeCodes = new Dictionary<Type, ushort>();
        
        public static void Init()
        {
            var commandAttribute = typeof(CommandAttribute);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes();
                foreach (var type in types)
                {
                    var attributes = type.GetCustomAttributes(commandAttribute, true);
                    var count = attributes.Length;
                    for (var i = 0; i < count; i++)
                    {
                        var attribute = (CommandAttribute) attributes[i];
                        codeTypes.Add(attribute.code, type);
                        typeCodes.Add(type, attribute.code);
                    }
                }
            }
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