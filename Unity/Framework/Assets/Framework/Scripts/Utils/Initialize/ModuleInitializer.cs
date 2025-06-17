using System;
using System.Reflection;
using Framework.Logger;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Initialize
{
    internal static class ModuleInitializer
    {
        public const string AssemblyModuleInitializerClassName = "AssemblyModuleInitializer";
        public const string AssemblyModuleInitializerMethodName = "Initialize";
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        private static void Init()
        {
            AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoaded;
        }
        
        private static void OnAssemblyLoaded(object sender, AssemblyLoadEventArgs args)
        {
            var loadedAssembly = args.LoadedAssembly;
            Log.DebugFormat("Assembly Loaded: {0}", loadedAssembly.FullName);
            
            ExecuteAttributeInitializers(loadedAssembly);
        }
        
        private static void ExecuteAttributeInitializers(Assembly assembly)
        {
            var type = assembly.GetType(AssemblyModuleInitializerClassName);
            if (type != null)
            {
                var methodInfo = type.GetMethod(AssemblyModuleInitializerMethodName, BindingFlags.Static | BindingFlags.NonPublic);
                if (methodInfo != null)
                {
                    methodInfo.Invoke(null, null);
                }
            }
        }

#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        public static void NotifyOnPlayStateChange()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingPlayMode)
            {
                AppDomain.CurrentDomain.AssemblyLoad -= OnAssemblyLoaded;
            }
        }
#endif
    }
}