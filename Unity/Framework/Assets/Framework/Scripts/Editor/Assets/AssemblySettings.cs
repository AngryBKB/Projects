using System;
using HybridCLR.Editor.Settings;
using UnityEditorInternal;
using UnityEngine;

namespace Framework.Editor
{
    [CreateAssetMenu(menuName = "Framework/Assets/Assembly/AssemblySettings", fileName = nameof(AssemblySettings), order = 6)]
    public class AssemblySettings : ScriptableObject
    {
        [Header("补充元数据AOT dlls")]
        public string[] patchAOTAssemblies;
        
        [Header("热更新Assembly Definitions")]
        public AssemblyAssetDefinition[] assemblyDefinitions;

        [Header("热更新dlls")]
        public AssemblyPathDefinition[] assemblies;

        public AssemblyDefinitionAsset[] GetAssemblyDefinitions()
        {
            if (assemblyDefinitions != null)
            {
                var count = assemblyDefinitions.Length;
                if (count > 0)
                {
                    var assets = new AssemblyDefinitionAsset[count];
                    for (var i = 0; i < count; i++)
                    {
                        assets[i] = assemblyDefinitions[i].asset;
                    }

                    return assets;
                }
            }
            
            return Array.Empty<AssemblyDefinitionAsset>();
        }

        public string[] GetAssemblies()
        {
            if (assemblies != null)
            {
                var count = assemblies.Length;
                if (count > 0)
                {
                    var assets = new string[count];
                    for (var i = 0; i < count; i++)
                    {
                        assets[i] = assemblies[i].path;
                    }

                    return assets;
                }
            }
            
            return Array.Empty<string>();
        }

        public string[] GetPatchAOTAssemblies()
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
            hybridCLRSettings.patchAOTAssemblies = GetPatchAOTAssemblies();
            hybridCLRSettings.hotUpdateAssemblyDefinitions = GetAssemblyDefinitions();
            hybridCLRSettings.hotUpdateAssemblies = GetAssemblies();
            HybridCLRSettings.Save();
        }
    }

    [Serializable]
    public struct AssemblyAssetDefinition
    {
        public AssemblyDefinitionAsset asset;
        //public AssemblyLoadPolicy policy;
    }

    [Serializable]
    public struct AssemblyPathDefinition
    {
        public string path;
        //public AssemblyLoadPolicy policy;
    }
}