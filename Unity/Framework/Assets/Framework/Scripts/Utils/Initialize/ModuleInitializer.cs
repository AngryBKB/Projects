using System;
using System.Reflection;
using Framework.Logger;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Initialize
{
    public static class ModuleInitializer
    {
        public const string AssemblyModuleInitializerNamespace = "__ILPost_Generate";
        public const string AssemblyModuleInitializerClassName = "AssemblyModuleInitializer";
        public const string AssemblyModuleInitializerMethodName = "Initialize";
        
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        private static void Init()
        {
            Log.DebugFormat("ModuleInitializer Init");
            AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoaded;
        }
        
        private static void OnAssemblyLoaded(object sender, AssemblyLoadEventArgs args)
        {
            OnAssemblyLoaded(args.LoadedAssembly);
        }

        public static void OnAssemblyLoaded(Assembly assembly)
        {
            Log.DebugFormat("Assembly Loaded: {0}", assembly.FullName);
            ExecuteAttributeInitializers(assembly);
        }
        
        private static void ExecuteAttributeInitializers(Assembly assembly)
        {
            string fullName;
            if (string.IsNullOrEmpty(AssemblyModuleInitializerNamespace))
            {
                fullName = AssemblyModuleInitializerClassName;
            }
            else
            {
                fullName = string.Format("{0}.{1}", AssemblyModuleInitializerNamespace, AssemblyModuleInitializerClassName);
            }
            
            var type = assembly.GetType(fullName);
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