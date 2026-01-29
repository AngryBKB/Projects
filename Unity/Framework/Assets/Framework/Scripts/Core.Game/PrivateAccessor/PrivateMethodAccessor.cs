using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace Framework.Core.Game
{
    public static class PrivateMethodAccessor
    {
        private static readonly Type voidType = typeof(void);
        private static readonly Dictionary<string, Delegate> methodCaches = new();

        public static TReturn InvokeMethod<TClass, TReturn>(TClass instance, string methodName, params object[] parameters)
        {
            var key = $"{typeof(TClass).FullName}.{methodName}";
            if (!methodCaches.TryGetValue(key, out var methodDelegate))
            {
                methodDelegate = CreateMethodDelegate<TClass, TReturn>(methodName);
                methodCaches[key] = methodDelegate;
            }

            return ((Func<TClass, object[], TReturn>)methodDelegate)(instance, parameters);
        }

        private static Func<TClass, object[], TReturn> CreateMethodDelegate<TClass, TReturn>(string methodName)
        {
            var type = typeof(TClass);
            var method = type.GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
            if (method == null)
            {
                throw new ArgumentException($"Method '{methodName}' not found");
            }

            var instanceParam = Expression.Parameter(type, "instance");
            var argsParam = Expression.Parameter(typeof(object[]), "args");

            var parameterInfos = method.GetParameters();
            var arguments = new Expression[parameterInfos.Length];

            for (var i = 0; i < parameterInfos.Length; i++)
            {
                var index = Expression.Constant(i);
                var parameterType = parameterInfos[i].ParameterType;
                var argAccess = Expression.ArrayIndex(argsParam, index);
                arguments[i] = Expression.Convert(argAccess, parameterType);
            }

            var methodCall = method.IsStatic ? Expression.Call(method, arguments) : Expression.Call(Expression.Convert(instanceParam, type), method, arguments);
            if (method.ReturnType == voidType)
            {
                var action = Expression.Lambda<Action<TClass, object[]>>(methodCall, instanceParam, argsParam).Compile();
                return (inst, args) =>
                {
                    action(inst, args);
                    return default;
                };
            }

            var convertedResult = Expression.Convert(methodCall, typeof(TReturn));
            return Expression.Lambda<Func<TClass, object[], TReturn>>(convertedResult, instanceParam, argsParam).Compile();
        }
    }
}