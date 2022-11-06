using System;
using System.Collections.Generic;
using System.Reflection;

namespace Framework.Core
{
    public static class StringEvaluator
    {
        private static readonly Dictionary<string, string> cachedValues = new Dictionary<string, string>();
        
        public static string EvaluateProperty(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return string.Empty;
            }
            
            int index = name.LastIndexOf('.');
            if (index < 0)
            {
                return name;
            }

            var className = name.Substring(0, index);
            var propName = name.Substring(index + 1);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var type = assembly.GetType(className, false, false);
                if (type == null)
                {
                    continue;
                }
                
                try
                {
                    const BindingFlags invokeAttr = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.GetField | BindingFlags.GetProperty;
                    var value = type.InvokeMember(propName, invokeAttr, null, null, null);
                    if (value != null)
                    {
                        return value.ToString();
                    }
                }
                catch
                {
                    // ignored
                }
            }
            
            return name;
        }

        public static string Evaluate(string input, char startDelimiter = '{', char endDelimiter = '}', bool cache = false)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            if (cache && cachedValues.TryGetValue(input, out var result))
            {
                return result;
            }

            result = input;
            while (true)
            {
                int startIndex = result.IndexOf(startDelimiter);
                if (startIndex < 0)
                {
                    break;
                }
                
                int endIndex = result.IndexOf(endDelimiter, startIndex + 1);
                if (endIndex < startIndex)
                {
                    break;
                }
                
                var token = result.Substring(startIndex + 1, endIndex - startIndex - 1);
                var tokenValue = EvaluateProperty(token);
                result = result.Substring(0, startIndex) + tokenValue + result.Substring(endIndex + 1);
            }

            if (cache)
            {
                cachedValues.Add(input, result);
            }
            
            return result;
        }

        public static void ClearCache()
        {
            cachedValues.Clear();
        }
    }
}