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
        [RuntimeInitializeOnLoadMethod]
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
            var types = assembly.GetTypes();
            foreach (var type in types)
            {
                var methodInfos = type.GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                foreach (var methodInfo in methodInfos)
                {
                    if (methodInfo.GetCustomAttribute<ModuleInitializeAttribute>() != null)
                    {
                        methodInfo.Invoke(null, null);
                    }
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