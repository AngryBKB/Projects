using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Framework.CodeGen;
using Mono.Cecil;
using Mono.Cecil.Rocks;
using Framework.Initialize;
using Mono.Cecil.Cil;
using Unity.CompilationPipeline.Common.ILPostProcessing;

namespace Framework.ModuleInitialize.CodeGen
{
    public class ModuleInitializeILPP : ILPostProcessor
    {
        private AssemblyDefinition assemblyDefinition;
        private ModuleDefinition moduleDefinition;
        private IAssemblyResolver assemblyResolver;
        private ModuleDefinition frameworkUtilsModuleDefinition;

        private TypeReference moduleInitializeAttribute_TypeReference;
        
        private const string Framework_Utils_Assembly_Name = "Framework.Utils";
        private const string Framework_Utils_Module_Name = Framework_Utils_Assembly_Name + ".dll";

        private readonly ILogger log = new ILPostProcessorLogger();
        
        private readonly List<MethodReference> moduleInitializeMethods = new List<MethodReference>();

        public override ILPostProcessor GetInstance()
        {
            return new ModuleInitializeILPP();
        }

        public override bool WillProcess(ICompiledAssembly compiledAssembly)
        {
            return compiledAssembly.Name == Framework_Utils_Assembly_Name || compiledAssembly.References.Any(file => Path.GetFileNameWithoutExtension(file) == Framework_Utils_Assembly_Name);
        }

        public override ILPostProcessResult Process(ICompiledAssembly compiledAssembly)
        {
            assemblyDefinition = CodeGenHelpers.ReadAssemblyDefinition(compiledAssembly, out assemblyResolver);
            moduleDefinition = assemblyDefinition.MainModule;
            if (moduleDefinition != null)
            {
                frameworkUtilsModuleDefinition = assemblyDefinition.FindBaseModule(Framework_Utils_Module_Name, assemblyResolver);
                if (frameworkUtilsModuleDefinition != null)
                {
                    ImportReferences();
                    CollectModuleInitializes();
                    ProcessModuleInitializes();
                }
            }

            return CodeGenHelpers.WriteAssemblyDefinition(assemblyDefinition, log.messages);
        }

        private void ImportReferences()
        {
            foreach (var typeDefinition in frameworkUtilsModuleDefinition.GetAllTypes())
            {
                var name = typeDefinition.Name;
                if (moduleInitializeAttribute_TypeReference == null && name == nameof(ModuleInitializeAttribute))
                {
                    moduleInitializeAttribute_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                }
            }
        }

        private void CollectModuleInitializes()
        {
            var void_TypeDefinition = moduleDefinition.TypeSystem.Void.Resolve();
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                foreach (var methodDefinition in typeDefinition.Methods)
                {
                    if (!methodDefinition.HasCustomAttributes)
                    {
                        continue;
                    }

                    var customAttribute = methodDefinition.FindCustomAttribute(nameof(ModuleInitializeAttribute));
                    if (customAttribute == null)
                    {
                        continue;
                    }

                    if (!methodDefinition.IsStatic)
                    {
                        log.Error($"Method {methodDefinition.Name} of type {typeDefinition.Name} is marked with {nameof(ModuleInitializeAttribute)} but is not static!", methodDefinition);
                        continue;
                    }

                    if (!methodDefinition.IsPublic)
                    {
                        log.Error($"Method {methodDefinition.Name} of type {typeDefinition.Name} is marked with {nameof(ModuleInitializeAttribute)} but is not public!", methodDefinition);
                        continue;
                    }
                    
                    if (methodDefinition.HasParameters)
                    {
                        log.Error($"Method {methodDefinition.Name} of type {typeDefinition.Name} is marked with {nameof(ModuleInitializeAttribute)} but has parameters!", methodDefinition);
                        continue;
                    }

                    if (methodDefinition.HasGenericParameters)
                    {
                        log.Error($"Method {methodDefinition.Name} of type {typeDefinition.Name} is marked with {nameof(ModuleInitializeAttribute)} but has generic parameters!", methodDefinition);
                        continue;
                    }

                    if (methodDefinition.ReturnType.Resolve() != void_TypeDefinition)
                    {
                        log.Error($"Method {methodDefinition.Name} of type {typeDefinition.Name} is marked with {nameof(ModuleInitializeAttribute)} but does not return void!", methodDefinition);
                        continue;
                    }

                    if (methodDefinition.FindCustomAttribute(nameof(AsyncStateMachineAttribute)) != null)
                    {
                        log.Error($"Method {methodDefinition.Name} of type {typeDefinition.Name} is marked with {nameof(ModuleInitializeAttribute)} but is async!", methodDefinition);
                        continue;
                    }

                    moduleInitializeMethods.Add(moduleDefinition.ImportReference(methodDefinition));
                }
            }
        }

        private void ProcessModuleInitializes()
        {
            AddModuleInitializes(moduleDefinition, moduleInitializeMethods);
        }

        public static void AddModuleInitializes(ModuleDefinition moduleDefinition, List<MethodReference> moduleInitializeMethods)
        {
            if (moduleInitializeMethods == null)
            {
                return;
            }
            
            var count = moduleInitializeMethods.Count;
            if (count == 0)
            {
                return;
            }
            
            var (_, initialize_MethodDefinition) = CreateType(moduleDefinition);

            var body = initialize_MethodDefinition.Body;
            var retInstruction = body.Instructions[body.Instructions.Count - 1];
            
            var ilProcessor = body.GetILProcessor();
            //ilProcessor.Clear();

            for (var i = 0; i < count; i++)
            {
                var methodReference = moduleInitializeMethods[i];
                var instruction = ilProcessor.Create(OpCodes.Call, methodReference);
                ilProcessor.InsertBefore(retInstruction, instruction);
            }

            //ilProcessor.Emit(OpCodes.Ret);
            //body.Optimize();
        }

        public static (TypeDefinition, MethodDefinition) CreateType(ModuleDefinition moduleDefinition)
        {
            TypeDefinition initializer_TypeDefinition = null;
            MethodDefinition initialize_MethodDefinition = null;
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (typeDefinition.Name == ModuleInitializer.AssemblyModuleInitializerClassName)
                {
                    initializer_TypeDefinition = typeDefinition;
                    foreach (var methodDefinition in typeDefinition.Methods)
                    {
                        if (methodDefinition.Name == ModuleInitializer.AssemblyModuleInitializerMethodName)
                        {
                            initialize_MethodDefinition = methodDefinition;
                            break;
                        }
                    }
                }
            }

            if (initializer_TypeDefinition == null)
            {
                initializer_TypeDefinition = new TypeDefinition(ModuleInitializer.AssemblyModuleInitializerNamespace, ModuleInitializer.AssemblyModuleInitializerClassName, TypeAttributes.AnsiClass | TypeAttributes.NotPublic | TypeAttributes.Sealed | TypeAttributes.Abstract | TypeAttributes.BeforeFieldInit, moduleDefinition.TypeSystem.Object);
                moduleDefinition.Types.Add(initializer_TypeDefinition);
            }

            if (initialize_MethodDefinition == null)
            {
                initialize_MethodDefinition = new MethodDefinition(ModuleInitializer.AssemblyModuleInitializerMethodName, MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.Void);
                var body = initialize_MethodDefinition.Body;
                var ilProcessor = body.GetILProcessor();
                ilProcessor.Clear();
                ilProcessor.Emit(OpCodes.Ret);
                
                initializer_TypeDefinition.Methods.Add(initialize_MethodDefinition);
            }
            
            return (initializer_TypeDefinition, initialize_MethodDefinition);
        }
    }
}