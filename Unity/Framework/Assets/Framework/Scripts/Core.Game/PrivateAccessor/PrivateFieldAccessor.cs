using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace Framework.Core.Game
{
    public static class PrivateFieldAccessor
    {
        private static readonly Dictionary<string, Delegate> getters = new();
        private static readonly Dictionary<string, Delegate> setters = new();

        public static TType GetFieldValue<TClass, TType>(TClass instance, string fieldName)
        {
            var typeClass = typeof(TClass);
            var key = $"{typeClass.FullName}.{fieldName}";

            if (!getters.TryGetValue(key, out var getter))
            {
                var field = typeClass.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
                if (field == null)
                {
                    throw new ArgumentException($"Field '{fieldName}' not found");
                }

                var param = Expression.Parameter(typeClass);
                var fieldAccess = Expression.Field(param, field);
                var convert = Expression.Convert(fieldAccess, typeof(TType));
                getter = Expression.Lambda<Func<TClass, TType>>(convert, param).Compile();

                getters[key] = getter;
            }

            return ((Func<TClass, TType>)getter)(instance);
        }

        public static void SetFieldValue<TClass, TType>(TClass instance, string fieldName, TType value)
        {
            var typeClass = typeof(TClass);
            var key = $"{typeClass.FullName}.{fieldName}";

            if (!setters.TryGetValue(key, out var setter))
            {
                var field = typeClass.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
                if (field == null)
                {
                    throw new ArgumentException($"Field '{fieldName}' not found");
                }

                var param = Expression.Parameter(typeClass);
                var fieldAccess = Expression.Field(param, field);

                var typeFiled = typeof(TType);
                var valueParam = Expression.Parameter(typeFiled, "value");
                var convertedValue = Expression.Convert(valueParam, typeFiled);
                var assignExpr = Expression.Assign(fieldAccess, convertedValue);
                setter = Expression.Lambda<Action<TClass, TType>>(assignExpr, param, valueParam).Compile();

                setters[key] = setter;
            }

            ((Action<TClass, TType>)setter)(instance, value);
        }
    }
}