using System;
using System.Collections.Generic;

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
            var messageAttribute = typeof(MessageBaseAttribute);
            
            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes();
                foreach (var type in types)
                {
                    var attributes = type.GetCustomAttributes(messageAttribute, true);
                    var count = attributes.Length;
                    for (var i = 0; i < count; i++)
                    {
                        var attribute = (MessageBaseAttribute) attributes[i];
                        if (attribute.type == MessageBaseAttribute.Type.Message)
                        {
                            typeCodes.Add(type, attribute.code);
                            codeTypes.Add(attribute.code, type);
                        }
                        else if (attribute.type == MessageBaseAttribute.Type.Handler)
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