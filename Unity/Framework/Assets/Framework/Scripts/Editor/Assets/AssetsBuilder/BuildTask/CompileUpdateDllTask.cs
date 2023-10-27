using System.IO;
using Framework.Core;
using HybridCLR.Editor;
using HybridCLR.Editor.Commands;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    public class CompileUpdateDllTask : IBuildTask
    {
        public void Run(BuildContext context)
        {
            CompileDllCommand.CompileDll(context.buildParameters.buildTarget);
            var container = AssetDatabase.LoadAssetAtPath<AssemblyContainer>("Assets/Contents/Patches/AssemblyContainer.asset");
            EditorUtility.SetDirty(container);
            
            CopyAOTAssemblies(context, container);
            CopyHotUpdateAssemblies(context, container);
            
            AssetDatabase.SaveAssetIfDirty(container);
        }
        
        public static void CopyAOTAssemblies(BuildContext context, AssemblyContainer container)
        {
            string aotAssembliesSrcDir = SettingsUtil.GetAssembliesPostIl2CppStripDir(context.buildParameters.buildTarget);
            container.aotAssemblies.Clear();

            foreach (var dll in SettingsUtil.AOTAssemblyNames)
            {
                string dllPath = StringUtility.Format("{0}/{1}.dll", aotAssembliesSrcDir, dll);
                if (!File.Exists(dllPath))
                {
                    Debug.LogError($"ab中添加AOT补充元数据dll:{dllPath} 时发生错误,文件不存在。裁剪后的AOT dll在BuildPlayer时才能生成，因此需要你先构建一次游戏App后再打包。");
                    continue;
                }

                var destPath = StringUtility.Format("Assets/Contents/Patches/{0}.bytes", dll);
                IOUtility.CopyFile(dllPath, destPath);
                AssetDatabase.ImportAsset(destPath);
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(destPath);
                container.aotAssemblies.Add(asset);
            }
        }
        
        public static void CopyHotUpdateAssemblies(BuildContext context, AssemblyContainer container)
        {
            string hotfixDllSrcDir = SettingsUtil.GetHotUpdateDllsOutputDirByTarget(context.buildParameters.buildTarget);
            container.hotAssemblies.Clear();
            
            foreach (var dll in SettingsUtil.HotUpdateAssemblyNamesExcludePreserved)
            {
                string dllPath = StringUtility.Format("{0}/{1}.dll", hotfixDllSrcDir, dll);
                
                var destPath = StringUtility.Format("Assets/Contents/Patches/{0}.bytes", dll);
                IOUtility.CopyFile(dllPath, destPath);
                AssetDatabase.ImportAsset(destPath);
                var asset = AssetDatabase.LoadAssetAtPath<TextAsset>(destPath);
                container.hotAssemblies.Add(asset);
            }
            
            AssetDatabase.SaveAssetIfDirty(container);
        }
    }
}