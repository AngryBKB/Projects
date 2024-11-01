using System;
using System.Collections.Generic;
using System.Reflection;

namespace Examples
{
    public static class MessageTypeHelper
    {
        private static readonly Dictionary<Type, ushort> typeCodes = new Dictionary<Type, ushort>();
        private static readonly Dictionary<ushort, Type> codeTypes = new Dictionary<ushort, Type>();
        private static readonly Dictionary<ushort, Type> handlerTypes = new Dictionary<ushort, Type>();

        public static void Init()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes();
                var attributeType = typeof(MessageAttribute);
            
                foreach (var type in types)
                {
                    var attributes = type.GetCustomAttributes(attributeType, true);
                    for (var i = 0; i < attributes.Length; i++)
                    {
                        var attribute = (MessageAttribute)attributes[i];
                        if (attribute.type == MessageAttribute.Type.Message)
                        {
                            typeCodes.Add(type, attribute.code);
                            codeTypes.Add(attribute.code, type);
                        }
                        else if (attribute.type == MessageAttribute.Type.Handler)
                        {
                            handlerTypes.Add(attribute.code, type);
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

        public static Type GetHandler(ushort code)
        {
            if (handlerTypes.TryGetValue(code, out var type))
            {
                return type;
            }

            return null;
        }
    }
}