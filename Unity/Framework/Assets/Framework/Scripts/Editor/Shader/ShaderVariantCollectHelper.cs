using System;
using System.Reflection;
using UnityEditor;

namespace Framework.Editor
{
    public static class ShaderVariantCollectHelper
    {
        public static void ClearCurrentShaderVariantCollection()
        {
            InvokeMethod(typeof(ShaderUtil), "ClearCurrentShaderVariantCollection", BindingFlags.Static | BindingFlags.NonPublic, null);
        }

        public static void SaveCurrentShaderVariantCollection(string path)
        {
            AssetDatabase.DeleteAsset(path);
            InvokeMethod(typeof(ShaderUtil), "SaveCurrentShaderVariantCollection", BindingFlags.Static | BindingFlags.NonPublic, null, path);
        }

        private static void InvokeMethod(Type type, string name, BindingFlags flags, object obj, params object[] parameters)
        {
            var methodInfo = type.GetMethod(name, flags);
            if (methodInfo != null)
            {
                methodInfo.Invoke(null, parameters);
            }
        }
    }
}