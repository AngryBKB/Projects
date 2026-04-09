using System.Collections.Generic;
using System.IO;
using System.Linq;
using Framework.CodeGen;
using Framework.ModuleInitialize.CodeGen;
using Framework.Pool;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
using Unity.CompilationPipeline.Common.ILPostProcessing;
using ILogger = Framework.CodeGen.ILogger;

namespace Framework.Core.Game.CodeGen
{
    public class CoreGameILPP : ILPostProcessor
    {
        private bool isFrameworkCoreGameAssembly;
        private AssemblyDefinition assemblyDefinition;
        private ModuleDefinition moduleDefinition;
        private IAssemblyResolver assemblyResolver;
        private ModuleDefinition coreGameModuleDefinition;
        private bool isDefineEditor;

        private TypeReference uiConfig_TypeReference;
        private TypeReference uiOperation_TypeReference;
        private TypeReference customUIOperationAttribute_TypeReference;
        private MethodReference customCreateUIOperationDelegateCtor_MethodReference;
        private MethodReference registerCustomUIOperation_MethodReference;
        private MethodDefinition initialize_MethodDefinition;

        private readonly ILogger log = new ILPostProcessorLogger();
        private readonly List<CollectCustomUIOperation> collectCustomUIOperations = new List<CollectCustomUIOperation>();

        private const string Framework_Core_Game_Assembly_Name = "Framework.Core.Game";
        private const string Framework_Core_Game_Module_Name = Framework_Core_Game_Assembly_Name + ".dll";
        
        public override ILPostProcessor GetInstance()
        {
            return this;
        }

        public override bool WillProcess(ICompiledAssembly compiledAssembly)
        {
            return compiledAssembly.Name == Framework_Core_Game_Assembly_Name || compiledAssembly.References.Any(file => Path.GetFileNameWithoutExtension(file) == Framework_Core_Game_Assembly_Name);
        }

        public override ILPostProcessResult Process(ICompiledAssembly compiledAssembly)
        {
            isFrameworkCoreGameAssembly = compiledAssembly.Name == Framework_Core_Game_Assembly_Name;
            assemblyDefinition = CodeGenHelpers.ReadAssemblyDefinition(compiledAssembly, out assemblyResolver);
            isDefineEditor = compiledAssembly.Defines.Any(define => define == "UNITY_EDITOR");
            moduleDefinition = assemblyDefinition.MainModule;
            if (moduleDefinition != null)
            {
                coreGameModuleDefinition = assemblyDefinition.FindBaseModule(Framework_Core_Game_Module_Name, assemblyResolver);
                if (coreGameModuleDefinition != null)
                {
                    ImportReferences();
                    ProcessCustomUIOperations();
                    ProcessAccess();
                }
            }

            return CodeGenHelpers.WriteAssemblyDefinition(assemblyDefinition, log.messages);
        }

        private void ImportReferences()
        {
            uiConfig_TypeReference = moduleDefinition.ImportReference(typeof(UIConfig));
            uiOperation_TypeReference = moduleDefinition.ImportReference(typeof(UIOperation));
            customUIOperationAttribute_TypeReference = moduleDefinition.ImportReference(typeof(CustomUIOperationAttribute));
            
            var typeDefinition = moduleDefinition.ImportReference(typeof(CustomCreateUIOperationDelegate)).Resolve();
            customCreateUIOperationDelegateCtor_MethodReference = moduleDefinition.ImportReference(typeDefinition.FindCtor());

            typeDefinition = moduleDefinition.ImportReference(typeof(UIManager)).Resolve();
            var methodDefinition = typeDefinition.FindMethod(nameof(UIManager.RegisterCustomUIOperation));
            registerCustomUIOperation_MethodReference = moduleDefinition.ImportReference(methodDefinition);
        }

        private void ProcessCustomUIOperations()
        {
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (!typeDefinition.HasCustomAttributes || typeDefinition.IsAbstract)
                {
                    continue;
                }

                var allCustomUIOperationIds = ListPool<int>.Get();
                foreach (var customAttribute in typeDefinition.CustomAttributes)
                {
                    if (customAttribute.AttributeType.Is(customUIOperationAttribute_TypeReference) && customAttribute.TryGetField<int>(nameof(CustomUIOperationAttribute.id), out var id))
                    {
                            
                        allCustomUIOperationIds.Add(id);
                    }
                }
                
                if (allCustomUIOperationIds.Count > 0)
                {
                    if (!typeDefinition.Is(uiOperation_TypeReference))
                    {
                        log.Error($"{typeDefinition.FullName} is not a UIOperation, please make it a UIOperation.", typeDefinition);
                        goto A;
                    }

                    if (typeDefinition.IsNotPublic)
                    {
                        log.Error($"{typeDefinition.FullName} is not public, please make it public.", typeDefinition);
                        goto A;
                    }

                    if (typeDefinition.HasGenericParameters)
                    {
                        log.Warning($"{typeDefinition.FullName} has generic parameters, not supported now.", typeDefinition);
                        goto A;
                    }

                    var ctor = typeDefinition.GetConstructors().FirstOrDefault(m =>
                    {
                        if (m.HasParameters && m.Parameters.Count == 1 && m.Parameters[0].ParameterType.Is(uiConfig_TypeReference))
                        {
                            return true;
                        }

                        return false;
                    });

                    if (ctor == null)
                    {
                        log.Error($"{typeDefinition.FullName} has no constructor with parameter of type {uiConfig_TypeReference.FullName}, please make it.", typeDefinition);
                        goto A;
                    }
                    
                    var methodDefinition = new MethodDefinition("__ILPost_Generate_CustomUIOperation", MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, uiOperation_TypeReference);
                    typeDefinition.Methods.Add(methodDefinition);
                    
                    var configParam = new ParameterDefinition("config", ParameterAttributes.None, uiConfig_TypeReference);
                    methodDefinition.Parameters.Add(configParam);
                    
                    var ilProcessor = methodDefinition.Body.GetILProcessor();
                    ilProcessor.Clear();
                    
                    ilProcessor.Emit(OpCodes.Ldarg_0);
                    ilProcessor.Emit(OpCodes.Newobj, ctor);
                    ilProcessor.Emit(OpCodes.Ret);
                    
                    foreach (var id in allCustomUIOperationIds)
                    {
                        collectCustomUIOperations.Add(new CollectCustomUIOperation(id, methodDefinition));
                    }
                }

                A:
                ListPool<int>.Release(allCustomUIOperationIds);
            }

            ProcessCollectCustomUIOperations();
        }

        private void ProcessCollectCustomUIOperations()
        {
            if (collectCustomUIOperations.Count == 0)
            {
                return;
            }
            
            if (initialize_MethodDefinition == null)
            {
                var initializer_TypeDefinition = new TypeDefinition("__ILPost_Generate", "CustomCreateUIOperationInitializer", TypeAttributes.AnsiClass | TypeAttributes.NotPublic | TypeAttributes.Sealed | TypeAttributes.Abstract | TypeAttributes.BeforeFieldInit, moduleDefinition.TypeSystem.Object);
                moduleDefinition.Types.Add(initializer_TypeDefinition);
                
                initialize_MethodDefinition = new MethodDefinition("Initialize", MethodAttributes.Public | MethodAttributes.Static | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.Void);
                initializer_TypeDefinition.Methods.Add(initialize_MethodDefinition);
                
                initialize_MethodDefinition.AddRuntimeInitializeOnLoadAttribute(assemblyDefinition);
                if (isDefineEditor)
                {
                    initialize_MethodDefinition.AddInitializeOnLoadAttribute(assemblyDefinition);
                }
            }
            
            var body = initialize_MethodDefinition.Body;
            var ilProcessor = body.GetILProcessor();
            ilProcessor.Clear();

            foreach (var collectCustomUIOperation in collectCustomUIOperations)
            {
                ilProcessor.Emit(OpCodes.Ldc_I4, collectCustomUIOperation.id);
                ilProcessor.Emit(OpCodes.Ldnull);
                ilProcessor.Emit(OpCodes.Ldftn, collectCustomUIOperation.methodDefinition);
                ilProcessor.Emit(OpCodes.Newobj, customCreateUIOperationDelegateCtor_MethodReference);
                ilProcessor.Emit(OpCodes.Call, registerCustomUIOperation_MethodReference);
                ilProcessor.Emit(OpCodes.Nop);
            }
            
            ilProcessor.Emit(OpCodes.Ret);
            body.Optimize();
            
            ModuleInitializeILPP.AddModuleInitializes(moduleDefinition, new List<MethodReference> { moduleDefinition.ImportReference(initialize_MethodDefinition) });
        }
        
        private void ProcessAccess()
        {
            if (!isFrameworkCoreGameAssembly)
            {
                return;
            }
            
            //registerCustomUIOperation_MethodReference.Resolve().IsPublic = true;
        }
        
        private struct CollectCustomUIOperation
        {
            public readonly int id;
            public readonly MethodDefinition methodDefinition;
            
            public CollectCustomUIOperation(int id, MethodDefinition methodDefinition)
            {
                this.id = id;
                this.methodDefinition = methodDefinition;
            }
        }
    }
}