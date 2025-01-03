using System;
using System.Collections.Generic;
using Framework.Core.Game;

namespace Examples
{
    public static partial class MessageTypeHelper
    {
        public static Dictionary<Type, ushort> typeCodes;
        public static Dictionary<ushort, Type> codeTypes;
        public static Dictionary<ushort, Type> handlerTypes;

        public static void Init()
        {
#if Server 
            RuntimeInit();
#else
            GenerateInit();
#endif
        }
        
        public static void RuntimeInit()
        {
            typeCodes = new Dictionary<Type, ushort>(64);
            codeTypes = new Dictionary<ushort, Type>(64);
            handlerTypes = new Dictionary<ushort, Type>(64);
            
            var messageAttribute = typeof(MessageBaseAttribute);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var messageType = typeof(IMessage);
            var requestType = typeof(IRequest);
            var responseType = typeof(IResponse);
            var messageHandlerType = typeof(IMessageHandler);
            var requestHandlerType = typeof(IRequestHandler);
            var responseHandlerType = typeof(IResponseHandler);
            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes();
                foreach (var type in types)
                {
                    if (type.IsInterface || type.IsAbstract)
                    {
                        continue;
                    }

                    if (messageType.IsAssignableFrom(type) || requestType.IsAssignableFrom(type) || responseType.IsAssignableFrom(type)
                        || messageHandlerType.IsAssignableFrom(type) || requestHandlerType.IsAssignableFrom(type) || responseHandlerType.IsAssignableFrom(type))
                    {
                        var attributes = type.GetCustomAttributes(messageAttribute, true);
                        var count = attributes.Length;
                        for (var i = 0; i < count; i++)
                        {
                            var attribute = (MessageBaseAttribute)attributes[i];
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