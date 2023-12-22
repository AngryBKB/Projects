using System.IO;
using Framework.Core;
using HybridCLR.Editor;
using HybridCLR.Editor.Commands;
using UnityEditor;
using UnityEngine;
using UnityEngine.WSA;

namespace Framework.Editor
{
    public class BuildAssemblyTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            var container = context.assetSettings.assemblyContainer;
            if (container == null)
            {
                return;
            }

            var path = AssetDatabase.GetAssetPath(container);
            var folder = Path.GetDirectoryName(path);
            
            CompileDllCommand.CompileDll(context.buildParameters.buildTarget);
            EditorUtility.SetDirty(container);
            
            CopyAOTAssemblies(context, container, folder);
            CopyHotAssemblies(context, container, folder);
            
            AssetDatabase.SaveAssetIfDirty(container);
        }
        
        public static void CopyAOTAssemblies(BuildContext context, AssemblyContainer container, string folder)
        {
            string aotAssembliesSrcDir = SettingsUtil.GetAssembliesPostIl2CppStripDir(context.buildParameters.buildTarget);
            container.aotAssemblies.Clear();

            var names = SettingsUtil.AOTAssemblyNames;
            foreach (var dll in names)
            {
                string dllPath = StringUtility.Format("{0}/{1}.dll", aotAssembliesSrcDir, dll);
                if (!File.Exists(dllPath))
                {
                    Debug.LogWarning($"ab中添加AOT补充元数据dll:{dllPath} 时发生错误,文件不存在。裁剪后的AOT dll在BuildPlayer时才能生成，因此需要你先构建一次游戏App后再打包。");
                    continue;
                }

                var destPath = StringUtility.Format("{0}/{1}.bytes", folder, dll);
                IOUtility.CopyFile(dllPath, destPath);
                AssetDatabase.ImportAsset(destPath);
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(destPath);
                container.aotAssemblies.Add(asset);
            }
        }
        
        public static void CopyHotAssemblies(BuildContext context, AssemblyContainer container, string folder)
        {
            string hotfixDllSrcDir = SettingsUtil.GetHotUpdateDllsOutputDirByTarget(context.buildParameters.buildTarget);
            container.hotAssemblies.Clear();

            var names = SettingsUtil.HotUpdateAssemblyNamesExcludePreserved;
            foreach (var dll in names)
            {
                string dllPath = StringUtility.Format("{0}/{1}.dll", hotfixDllSrcDir, dll);
                
                var destPath = StringUtility.Format("{0}/{1}.bytes", folder, dll);
                IOUtility.CopyFile(dllPath, destPath);
                AssetDatabase.ImportAsset(destPath);
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(destPath);
                container.hotAssemblies.Add(asset);
            }
        }
    }
}