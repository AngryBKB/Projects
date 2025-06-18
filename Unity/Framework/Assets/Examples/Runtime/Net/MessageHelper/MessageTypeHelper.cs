using System;
using System.Collections.Generic;

namespace Examples
{
    public static class MessageTypeHelper
    {
        //il post will make this `private`
        internal static Dictionary<Type, ushort> typeCodes;
        internal static Dictionary<ushort, Type> codeTypes;
        internal static Dictionary<ushort, Type> handlerTypes;

        public static void Init()
        {
#if Server || VS_Client
            RuntimeInit();
#endif
        }
        
#if Server || VS_Client
        public static void RuntimeInit()
        {
            typeCodes = new Dictionary<Type, ushort>(64);
            codeTypes = new Dictionary<ushort, Type>(64);
            handlerTypes = new Dictionary<ushort, Type>(64);
            
            var codeAttributeType = typeof(CodeAttribute);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var messageType = typeof(Framework.Core.Game.IMessage);
            var requestType = typeof(Framework.Core.Game.IRequest);
            var responseType = typeof(Framework.Core.Game.IResponse);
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
                        var attributes = type.GetCustomAttributes(codeAttributeType, true);
                        var count = attributes.Length;
                        for (var i = 0; i < count; i++)
                        {
                            var attribute = attributes[i];
                            if (attribute is MessageAttribute messageAttribute)
                            {
                                typeCodes.Add(type, messageAttribute.code);
                                codeTypes.Add(messageAttribute.code, type);
                            }
                            else if (attribute is MessageHandlerAttribute handlerAttribute)
                            {
                                handlerTypes.Add(handlerAttribute.code, type);
                            }
                        }
                    }
                }
            }
        }
#endif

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