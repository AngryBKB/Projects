using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Framework.Core;
using HybridCLR;
using UnityEngine;
using EventType = Framework.Core.EventType;

namespace Examples
{
    public class ExampleLauncher : Launcher
    {
        [SerializeField]
        private string patches = "Patches/AssemblyContainer.asset";
        
        [SerializeField]
        private string entry = "Prefabs/Entry.prefab";
        
        protected override void Awake()
        {
            base.Awake();
            Game.events.Add(EventType.OnPanelOpened, OnPanelOpened);
        }

        private void OnPanelOpened(params object[] args)
        {
            var id = (int)args[0];
            if (id == 1)
            {
                Destroy(gameObject);
            }
        }

        protected override IEnumerator StartGame()
        {
#if !UNITY_EDITOR
            LoadAssemblies();
#endif

            var asset = GameEntry.assets.LoadAsset<GameObject>(entry);
            yield return asset;
            asset.Instantiate();
            asset.Release();
        }

        private void LoadAssemblies()
        {
            var assets = GameEntry.assets.LoadAsset<AssemblyContainer>(patches);
            var container = (AssemblyContainer)assets.asset;
            LoadMetadataForAOTAssemblies(container.aotAssemblies);
            LoadHotAssemblies(container.hotAssemblies);

            assets.Release();
        }

        /// <summary>
        /// 为aot assembly加载原始metadata， 这个代码放aot或者热更新都行。
        /// 一旦加载后，如果AOT泛型函数对应native实现不存在，则自动替换为解释模式执行
        /// </summary>
        private static void LoadMetadataForAOTAssemblies(List<TextAsset> assemblies)
        {
            Debug.LogError("Start LoadMetadataForAOTAssemblies");
            
            /// 注意，补充元数据是给AOT dll补充元数据，而不是给热更新dll补充元数据。
            /// 热更新dll不缺元数据，不需要补充，如果调用LoadMetadataForAOTAssembly会返回错误
            const HomologousImageMode mode = HomologousImageMode.SuperSet;
            foreach (var assembly in assemblies)
            {
                // 加载assembly对应的dll，会自动为它hook。一旦aot泛型函数的native函数不存在，用解释器版本代码
                var err = RuntimeApi.LoadMetadataForAOTAssembly(assembly.bytes, HomologousImageMode.SuperSet);
                Debug.LogFormat("LoadMetadataForAOTAssembly:{0}. mode:{1} ret:{2}", assembly.name, mode, err);
            }
        }

        private static void LoadHotAssemblies(List<TextAsset> assemblies)
        {
            Debug.LogError("Start LoadHotAssemblies");
            
            foreach (var assembly in assemblies)
            {
                Assembly.Load(assembly.bytes);
                Debug.LogFormat("LoadHotAssemblies {0}", assembly.name);
            }
        }
        
        protected override void OnDestroy()
        {
            Game.events.Remove(EventType.OnPanelOpened, OnPanelOpened);
            base.OnDestroy();
        }
    }
}