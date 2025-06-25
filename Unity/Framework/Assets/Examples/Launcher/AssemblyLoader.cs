using System.Collections.Generic;
using System.Reflection;
using HybridCLR;
using UnityEngine;
using Framework.Core;
using Framework.Initialize;
using Framework.Logger;

namespace Examples.Launcher
{
    public static class AssemblyLoader
    {
        public static void Load(string path)
        {
            var asset = Assets.current.LoadAsset<AssemblyContainer>(path);
            var container = asset.Cast<AssemblyContainer>();
            LoadMetadataForAOTAssemblies(container.aotAssemblies);
            LoadHotAssemblies(container.hotAssemblies);

            asset.Release();
        }
        
        /// <summary>
        /// 为aot assembly加载原始metadata， 这个代码放aot或者热更新都行。
        /// 一旦加载后，如果AOT泛型函数对应native实现不存在，则自动替换为解释模式执行
        /// </summary>
        private static void LoadMetadataForAOTAssemblies(List<TextAsset> assemblies)
        {
            Log.Debug("Start LoadMetadataForAOTAssemblies");
            
            // 注意，补充元数据是给AOT dll补充元数据，而不是给热更新dll补充元数据。
            // 热更新dll不缺元数据，不需要补充，如果调用LoadMetadataForAOTAssembly会返回错误
            const HomologousImageMode mode = HomologousImageMode.SuperSet;
            foreach (var assembly in assemblies)
            {
                // 加载assembly对应的dll，会自动为它hook。一旦aot泛型函数的native函数不存在，用解释器版本代码
                var err = RuntimeApi.LoadMetadataForAOTAssembly(assembly.bytes, mode);
                Log.DebugFormat("LoadMetadataForAOTAssembly:{0}, mode:{1}, ret:{2}", assembly.name, mode, err);
            }
        }

        private static void LoadHotAssemblies(List<TextAsset> assemblies)
        {
            Log.Debug("Start LoadHotAssemblies");
            
            foreach (var assembly in assemblies)
            {
                var loadedAssembly = Assembly.Load(assembly.bytes);
                Log.DebugFormat("LoadHotAssemblies:{0}", assembly.name);

                ModuleInitializer.OnAssemblyLoaded(loadedAssembly);
            }
        }
    }
}