using System;
using HybridCLR.Editor.Settings;
using UnityEditorInternal;
using UnityEngine;

namespace Framework.Core
{
    [CreateAssetMenu(menuName = "Framework/Assets/Assembly/HotSettings", fileName = nameof(AssemblyHotSettings), order = 6)]
    public class AssemblyHotSettings : ScriptableObject
    {
        [Header("热更新Assembly Definitions")]
        public AssemblyAssetHotDefinition[] assetHotDefinitions;

        [Header("热更新dlls")]
        public AssemblyDllHotDefinition[] dllHotDefinitions;
        
        [Header("补充元数据AOT dlls")]
        public string[] patchAOTAssemblies;

        public AssemblyDefinitionAsset[] GetAllHotAssemblyDefinitions()
        {
            if (assetHotDefinitions != null)
            {
                var count = assetHotDefinitions.Length;
                if (count > 0)
                {
                    var assets = new AssemblyDefinitionAsset[count];
                    for (var i = 0; i < count; i++)
                    {
                        assets[i] = assetHotDefinitions[i].asset;
                    }

                    return assets;
                }
            }
            
            return Array.Empty<AssemblyDefinitionAsset>();
        }

        public string[] GetAllHotAssemblyDlls()
        {
            if (dllHotDefinitions != null)
            {
                var count = dllHotDefinitions.Length;
                if (count > 0)
                {
                    var assets = new string[count];
                    for (var i = 0; i < count; i++)
                    {
                        assets[i] = dllHotDefinitions[i].path;
                    }

                    return assets;
                }
            }
            
            return Array.Empty<string>();
        }

        public string[] GetPatchAotAssemblies()
        {
            if (patchAOTAssemblies != null)
            {
                var count = patchAOTAssemblies.Length;
                if (count > 0)
                {
                    var assets = new string[count];
                    Array.Copy(patchAOTAssemblies, assets, count);
                    return assets;
                }
            }
            
            return Array.Empty<string>();
        }

        public void SetHybridSettingsForBuild()
        {
            var hybridCLRSettings = HybridCLRSettings.Instance;
            hybridCLRSettings.hotUpdateAssemblyDefinitions = GetAllHotAssemblyDefinitions();
            hybridCLRSettings.hotUpdateAssemblies = GetAllHotAssemblyDlls();
            hybridCLRSettings.patchAOTAssemblies = GetPatchAotAssemblies();
            HybridCLRSettings.Save();
        }
    }

    [Serializable]
    public struct AssemblyAssetHotDefinition
    {
        public AssemblyDefinitionAsset asset;
        //public AssemblyHotPolicy policy;
    }

    [Serializable]
    public struct AssemblyDllHotDefinition
    {
        public string path;
        //public AssemblyHotPolicy policy;
    }
}