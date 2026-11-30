using System.Linq;
using System.Reflection;
using Framework.Core;
using Mono.Cecil;
using Mono.Cecil.Cil;
using UnityEditor;
using Unity.CompilationPipeline.Common.ILPostProcessing;

namespace Framework.CodeGen
{
    /// <summary>
    /// 让 TMP 的 Project Settings 面板指向项目自定义资源路径，不改动包源码与磁盘 DLL。
    /// 1) Unity.TextMeshPro：TMP_PackageResourceImporter.OnGUI 的两个“是否已导入”检测路径
    /// 2) Unity.TextMeshPro.Editor：TMP_ResourceImporterProvider.GetTMPSettings 的 Resources.Load
    /// 新路径直接复用 TextMeshProHelper 的常量，修改路径时只需改那一处。
    /// </summary>
    public sealed class TMPPathsILPP : ILPostProcessor
    {
        private const string RuntimeAssembly = "Unity.TextMeshPro";
        private const string EditorAssembly = "Unity.TextMeshPro.Editor";

        private const string OldEssential = "Assets/TextMesh Pro/Resources/TMP Settings.asset";
        private const string OldExamples = "Assets/TextMesh Pro/Examples & Extras";
        private const string OldSettingsName = "TMP Settings";

        private const string NewSettings = TextMeshProHelper.TMP_SettingsPathEditor;
        private const string NewExamples = TextMeshProHelper.TMP_SettingsPathPrefixEditor + "TextMesh Pro/Examples & Extras";

        private readonly ILPostProcessorLogger log = new ILPostProcessorLogger();

        public override ILPostProcessor GetInstance()
        {
            return new TMPPathsILPP();
        }

        public override bool WillProcess(ICompiledAssembly compiledAssembly)
        {
            return compiledAssembly.Name == RuntimeAssembly
                || compiledAssembly.Name == EditorAssembly;
        }

        public override ILPostProcessResult Process(ICompiledAssembly compiledAssembly)
        {
            log.Clear();

            var assembly = CodeGenHelpers.ReadAssemblyDefinition(compiledAssembly, out _);
            var module = assembly.MainModule;

            if (compiledAssembly.Name == RuntimeAssembly)
            {
                PatchImporter(module);
            }
            else
            {
                PatchSettingsGetter(module);
            }

            return CodeGenHelpers.WriteAssemblyDefinition(assembly, log.messages);
        }

        private void PatchImporter(ModuleDefinition module)
        {
            var type = module.GetType("TMPro.TMP_PackageResourceImporter");
            var onGui = type?.Methods.FirstOrDefault(m => m.Name == "OnGUI" && m.HasBody);
            if (onGui == null)
            {
                return;
            }

            var essential = 0;
            var examples = 0;
            foreach (var instruction in onGui.Body.Instructions)
            {
                if (instruction.OpCode != OpCodes.Ldstr)
                {
                    continue;
                }

                var value = instruction.Operand as string;
                if (value == OldEssential)
                {
                    instruction.Operand = NewSettings;
                    essential++;
                }
                else if (value == OldExamples)
                {
                    instruction.Operand = NewExamples;
                    examples++;
                }
            }

            if (essential != 1 || examples != 1)
            {
                log.Warning("[TMPPathsILPP] importer 路径替换数量异常：essential=" + essential
                    + ", examples=" + examples + "，请检查 TMP 版本");
            }
        }

        private void PatchSettingsGetter(ModuleDefinition module)
        {
            // TMP 3.0.9 里 GetTMPSettings 定义在 TMP_ResourceImporterProvider，不在 TMP_SettingsEditor。
            // 两个类型都试一下，兼容不同 TMP 版本。
            var type = module.GetType("TMPro.EditorUtilities.TMP_ResourceImporterProvider")
                ?? module.GetType("TMPro.EditorUtilities.TMP_SettingsEditor");
            var method = type?.Methods.FirstOrDefault(m => m.Name == "GetTMPSettings" && m.HasBody);
            if (method == null)
            {
                log.Warning("[TMPPathsILPP] 未找到 GetTMPSettings，跳过 Settings 子页改写");
                return;
            }

            var loadAtPath = FindLoadAssetAtPath(module);
            if (loadAtPath == null)
            {
                log.Warning("[TMPPathsILPP] 未找到 AssetDatabase.LoadAssetAtPath<T>，跳过 Settings 子页改写");
                return;
            }

            var instructions = method.Body.Instructions;
            Instruction pathInstruction = null;
            Instruction callInstruction = null;
            GenericInstanceMethod oldCall = null;

            foreach (var instruction in instructions)
            {
                if (instruction.OpCode == OpCodes.Ldstr
                    && (instruction.Operand as string) == OldSettingsName)
                {
                    pathInstruction = instruction;
                }
                else if (instruction.OpCode == OpCodes.Call
                         && instruction.Operand is GenericInstanceMethod call
                         && call.ElementMethod.Name == "Load"
                         && call.ElementMethod.DeclaringType.FullName == "UnityEngine.Resources")
                {
                    callInstruction = instruction;
                    oldCall = call;
                }
            }

            if (pathInstruction == null || callInstruction == null
                || oldCall == null || oldCall.GenericArguments.Count != 1)
            {
                log.Warning("[TMPPathsILPP] GetTMPSettings 指令形态与预期不符，跳过改写");
                return;
            }

            pathInstruction.Operand = NewSettings;

            // 直接复用原 Resources.Load<TMP_Settings> 的泛型实参，免去跨程序集解析类型
            var newCall = new GenericInstanceMethod(loadAtPath);
            newCall.GenericArguments.Add(oldCall.GenericArguments[0]);
            callInstruction.Operand = newCall;
        }

        private static MethodReference FindLoadAssetAtPath(ModuleDefinition module)
        {
            var method = typeof(AssetDatabase).GetMethods(BindingFlags.Static | BindingFlags.Public)
                .FirstOrDefault(m => m.Name == "LoadAssetAtPath"
                    && m.IsGenericMethodDefinition
                    && m.GetGenericArguments().Length == 1
                    && m.GetParameters().Length == 1);

            return method == null ? null : module.ImportReference(method);
        }
    }
}
