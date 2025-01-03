using System;
using System.Collections.Generic;

namespace Examples.Lockstep
{
    public static partial class CommandTypeHelper
    {
        public static Dictionary<ushort, Type> codeTypes;
        public static Dictionary<Type, ushort> typeCodes;
        
        public static void Init()
        {
            GenerateInit();
        }

        public static void RuntimeInit()
        {
            codeTypes = new Dictionary<ushort, Type>();
            typeCodes = new Dictionary<Type, ushort>();
            
            var commandAttribute = typeof(CommandAttribute);
            var commandType = typeof(ICommand);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes();
                foreach (var type in types)
                {
                    if (type.IsInterface || type.IsAbstract)
                    {
                        continue;
                    }
                    
                    if (commandType.IsAssignableFrom(type))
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