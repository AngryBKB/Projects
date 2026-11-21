using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Framework.CodeGen;
using Framework.ModuleInitialize.CodeGen;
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
            return new CoreGameILPP();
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
                    ProcessConfigConstructors();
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

                var allCustomUIOperationIds = new List<int>();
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
                        continue;
                    }

                    if (typeDefinition.IsNotPublic)
                    {
                        log.Error($"{typeDefinition.FullName} is not public, please make it public.", typeDefinition);
                        continue;
                    }

                    if (typeDefinition.HasGenericParameters)
                    {
                        log.Warning($"{typeDefinition.FullName} has generic parameters, not supported now.", typeDefinition);
                        continue;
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
                        continue;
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
        
        private void ProcessConfigConstructors()
        {
            var utilsModule = assemblyDefinition.FindBaseModule("Framework.Utils.dll", assemblyResolver);
            var binaryBufferType = utilsModule?.GetType("Framework.Buffers.BinaryBuffer");
            var configType = coreGameModuleDefinition.GetType("Framework.Core.Game.Config");
            if (binaryBufferType == null || configType == null)
            {
                log.Error("can not find BinaryBuffer or Config for config constructor generation.");
                return;
            }

            var extensionModule = assemblyDefinition.FindBaseModule("Framework.Core.Extension.dll", assemblyResolver);
            var extensionType = extensionModule?.GetType("Framework.Core.Extension.Extensions");
            var configCtor = ResolveConfigCtor(configType);
            var factories = new List<MethodDefinition>();
            var register = FindRegisterMethod(configType);
            if (register == null)
            {
                log.Error("Config has no Register method.", configType);
                return;
            }

            var registerReference = moduleDefinition.ImportReference(register);
            var getTypeFromHandle = moduleDefinition.ImportReference(typeof(Type).GetMethod(nameof(Type.GetTypeFromHandle)));
            var factoryCtor = ImportConfigFactoryCtor(moduleDefinition.ImportReference(binaryBufferType), moduleDefinition.ImportReference(configType));

            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (typeDefinition.IsAbstract || typeDefinition.FullName == configType.FullName || !typeDefinition.IsSubClassOf(configType.FullName))
                {
                    continue;
                }

                if (!typeDefinition.IsPublic)
                {
                    log.Error($"{typeDefinition.FullName} is not public.", typeDefinition);
                    continue;
                }

                var fields = new List<FieldDefinition>();
                CollectConfigFields(typeDefinition, configType.FullName, fields);
                if (!TryResolveReads(fields, binaryBufferType, extensionType, out var reads))
                {
                    continue;
                }

                var ctor = FindConfigCtor(typeDefinition, binaryBufferType.FullName);
                if (ctor == null)
                {
                    ctor = CreateCtor(typeDefinition, MethodAttributes.Public,
                        new ParameterDefinition("id", ParameterAttributes.None, moduleDefinition.TypeSystem.Int32),
                        new ParameterDefinition("buffer", ParameterAttributes.None, moduleDefinition.ImportReference(binaryBufferType)));
                    EmitConfigCtor(ctor, configCtor, reads);
                }
                else if (IsEmptyCtor(ctor))
                {
                    EmitConfigCtor(ctor, configCtor, reads);
                }

                factories.Add(EmitConfigFactory(typeDefinition, ctor, binaryBufferType, configType));
            }

            EmitConfigFactoryInitializer(factories, registerReference, getTypeFromHandle, factoryCtor);
        }

        private static MethodDefinition FindRegisterMethod(TypeDefinition configType)
        {
            foreach (var method in configType.Methods)
            {
                if (method.IsStatic && method.Name == "Register" && method.Parameters.Count == 2)
                {
                    return method;
                }
            }

            return null;
        }

        private MethodReference ImportConfigFactoryCtor(TypeReference binaryBufferType, TypeReference configType)
        {
            var funcType = new GenericInstanceType(moduleDefinition.ImportReference(typeof(Func<,,>)));
            funcType.GenericArguments.Add(moduleDefinition.TypeSystem.Int32);
            funcType.GenericArguments.Add(binaryBufferType);
            funcType.GenericArguments.Add(configType);
            var ctor = new MethodReference(".ctor", moduleDefinition.TypeSystem.Void, funcType)
            {
                HasThis = true
            };
            ctor.Parameters.Add(new ParameterDefinition(moduleDefinition.TypeSystem.Object));
            ctor.Parameters.Add(new ParameterDefinition(moduleDefinition.TypeSystem.IntPtr));
            return ctor;
        }

        private MethodDefinition EmitConfigFactory(TypeDefinition typeDefinition, MethodDefinition ctor, TypeDefinition binaryBufferType, TypeDefinition configType)
        {
            var method = new MethodDefinition("__ILPost_Create", MethodAttributes.Assembly | MethodAttributes.Static | MethodAttributes.HideBySig, moduleDefinition.ImportReference(configType));
            method.Parameters.Add(new ParameterDefinition("id", ParameterAttributes.None, moduleDefinition.TypeSystem.Int32));
            method.Parameters.Add(new ParameterDefinition("buffer", ParameterAttributes.None, moduleDefinition.ImportReference(binaryBufferType)));
            typeDefinition.Methods.Add(method);

            var ilProcessor = method.Body.GetILProcessor();
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldarg_1);
            ilProcessor.Emit(OpCodes.Newobj, ctor);
            ilProcessor.Emit(OpCodes.Castclass, moduleDefinition.ImportReference(configType));
            ilProcessor.Emit(OpCodes.Ret);
            method.Body.Optimize();
            return method;
        }

        private void EmitConfigFactoryInitializer(List<MethodDefinition> factories, MethodReference register, MethodReference getTypeFromHandle, MethodReference factoryCtor)
        {
            if (factories.Count == 0)
            {
                return;
            }

            var initializer = new TypeDefinition("__ILPost_Generate", "ConfigFactoryInitializer", TypeAttributes.AnsiClass | TypeAttributes.NotPublic | TypeAttributes.Sealed | TypeAttributes.Abstract | TypeAttributes.BeforeFieldInit, moduleDefinition.TypeSystem.Object);
            moduleDefinition.Types.Add(initializer);
            var initialize = new MethodDefinition("Initialize", MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.Void);
            initializer.Methods.Add(initialize);
            initialize.AddRuntimeInitializeOnLoadAttribute(assemblyDefinition, UnityEngine.RuntimeInitializeLoadType.BeforeSceneLoad);
            if (isDefineEditor)
            {
                initialize.AddInitializeOnLoadAttribute(assemblyDefinition);
            }

            var ilProcessor = initialize.Body.GetILProcessor();
            foreach (var factory in factories)
            {
                ilProcessor.Emit(OpCodes.Ldtoken, moduleDefinition.ImportReference(factory.DeclaringType));
                ilProcessor.Emit(OpCodes.Call, getTypeFromHandle);
                ilProcessor.Emit(OpCodes.Ldnull);
                ilProcessor.Emit(OpCodes.Ldftn, factory);
                ilProcessor.Emit(OpCodes.Newobj, factoryCtor);
                ilProcessor.Emit(OpCodes.Call, register);
            }

            ilProcessor.Emit(OpCodes.Ret);
            initialize.Body.Optimize();
            ModuleInitializeILPP.AddModuleInitializes(moduleDefinition, new List<MethodReference> { initialize });
        }

        private MethodReference ResolveConfigCtor(TypeDefinition referencedConfigType)
        {
            var localConfig = moduleDefinition.GetType("Framework.Core.Game.Config");
            if (localConfig != null)
            {
                var ctor = FindConfigBaseCtor(localConfig);
                if (ctor == null)
                {
                    ctor = CreateCtor(localConfig, MethodAttributes.Family, new ParameterDefinition("id", ParameterAttributes.None, moduleDefinition.TypeSystem.Int32));
                    EmitConfigIdCtor(ctor);
                }
                else if (IsEmptyCtor(ctor))
                {
                    EmitConfigIdCtor(ctor);
                }

                return ctor;
            }

            var existing = FindConfigBaseCtor(referencedConfigType);
            if (existing != null)
            {
                return moduleDefinition.ImportReference(existing);
            }

            var declaringType = moduleDefinition.ImportReference(referencedConfigType);
            var reference = new MethodReference(".ctor", moduleDefinition.TypeSystem.Void, declaringType)
            {
                HasThis = true
            };
            reference.Parameters.Add(new ParameterDefinition(moduleDefinition.TypeSystem.Int32));
            return reference;
        }

        private static MethodDefinition CreateCtor(TypeDefinition typeDefinition, MethodAttributes visibility, params ParameterDefinition[] parameters)
        {
            var ctor = new MethodDefinition(".ctor", visibility | MethodAttributes.HideBySig | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName, typeDefinition.Module.TypeSystem.Void);
            foreach (var parameter in parameters)
            {
                ctor.Parameters.Add(parameter);
            }

            typeDefinition.Methods.Add(ctor);
            return ctor;
        }

        private static MethodDefinition FindConfigBaseCtor(TypeDefinition configType)
        {
            foreach (var method in configType.Methods)
            {
                if (method.IsConstructor && !method.IsStatic && method.Parameters.Count == 1 && method.Parameters[0].ParameterType.MetadataType == MetadataType.Int32)
                {
                    return method;
                }
            }

            return null;
        }

        private static void CollectConfigFields(TypeDefinition typeDefinition, string configFullName, List<FieldDefinition> fields)
        {
            if (typeDefinition == null || typeDefinition.FullName == configFullName)
            {
                return;
            }

            CollectConfigFields(typeDefinition.BaseType?.Resolve(), configFullName, fields);
            var declared = new List<FieldDefinition>();
            foreach (var field in typeDefinition.Fields)
            {
                if (!field.IsPublic || field.IsStatic || field.IsSpecialName || field.HasConstant || IsConfigIgnored(field))
                {
                    continue;
                }

                declared.Add(field);
            }

            declared.Sort((a, b) => a.MetadataToken.RID.CompareTo(b.MetadataToken.RID));
            fields.AddRange(declared);
        }

        private static bool IsConfigIgnored(FieldDefinition field)
        {
            foreach (var attribute in field.CustomAttributes)
            {
                var attributeType = attribute.AttributeType;
                if (attributeType != null && attributeType.Name == nameof(ConfigIgnoreAttribute) && attributeType.Namespace == typeof(ConfigIgnoreAttribute).Namespace)
                {
                    return true;
                }
            }

            return false;
        }

        private bool TryResolveReads(List<FieldDefinition> fields, TypeDefinition binaryBufferType, TypeDefinition extensionType, out List<ConfigFieldRead> reads)
        {
            reads = new List<ConfigFieldRead>(fields.Count);
            foreach (var field in fields)
            {
                var fieldType = field.FieldType.Resolve();
                var isEnum = fieldType != null && fieldType.IsEnum;
                if (isEnum && fieldType.GetEnumUnderlyingType().MetadataType != MetadataType.Int32)
                {
                    log.Error($"{field.FullName} enum underlying type is not int.", field);
                    return false;
                }

                var readType = isEnum ? moduleDefinition.TypeSystem.Int32 : field.FieldType;
                var readMethod = FindReadMethod(binaryBufferType, readType)
                              ?? FindGenericArrayRead(binaryBufferType, field.FieldType, moduleDefinition)
                              ?? FindGenericValueRead(binaryBufferType, field.FieldType, moduleDefinition)
                              ?? FindReadMethod(extensionType, readType);
                if (readMethod == null)
                {
                    log.Error($"{field.FullName} has no BinaryBuffer.Read for {field.FieldType.FullName}.", field);
                    return false;
                }

                reads.Add(new ConfigFieldRead(field, moduleDefinition.ImportReference(readMethod), isEnum));
            }

            return true;
        }

        private static MethodDefinition FindReadMethod(TypeDefinition declaringType, TypeReference valueType)
        {
            if (declaringType == null)
            {
                return null;
            }

            foreach (var method in declaringType.Methods)
            {
                if (method.Name != "Read" || method.Parameters.Count != 1)
                {
                    continue;
                }

                if (method.Parameters[0].ParameterType is ByReferenceType byReference && byReference.ElementType.FullName == valueType.FullName)
                {
                    return method;
                }
            }

            return null;
        }

        // 数组字段（int[]/int[][]/int[][][]/float[]/Vector2[]/…，jagged）→ 泛型 Read<T>(out T[]/T[][]/T[][][])
        // 注意：jagged 数组每层 Rank 都是 1（T[][] 是「元素为 T[] 的 rank=1 数组」），按嵌套深度匹配而非 Rank
        private MethodReference FindGenericArrayRead(TypeDefinition bufferType, TypeReference fieldType, ModuleDefinition module)
        {
            var depth = 0;
            var element = fieldType;
            while (element is ArrayType arrayType)
            {
                if (arrayType.Rank != 1)
                {
                    return null;   // 矩形数组（int[,] 等）不支持，走原路径报错
                }

                depth++;
                element = arrayType.ElementType;
                if (depth > 3)
                {
                    return null;
                }
            }

            if (depth == 0 || element.Resolve()?.IsValueType != true)
            {
                return null;
            }

            foreach (var method in bufferType.Methods)
            {
                if (method.Name != "Read" || !method.HasGenericParameters || method.Parameters.Count != 1)
                {
                    continue;
                }

                if (method.Parameters[0].ParameterType is ByReferenceType byRef &&
                    IsGenericArrayShape(byRef.ElementType, depth))
                {
                    var instance = new GenericInstanceMethod(module.ImportReference(method));
                    instance.GenericArguments.Add(module.ImportReference(element));
                    return instance;
                }
            }

            return null;
        }

        // 参数形状是否为「深度为 depth 的 jagged 数组，最内层是泛型参数 T」
        private static bool IsGenericArrayShape(TypeReference type, int depth)
        {
            for (var i = 0; i < depth; i++)
            {
                if (type is not ArrayType arrayType || arrayType.Rank != 1)
                {
                    return false;
                }

                type = arrayType.ElementType;
            }

            return type is GenericParameter gp && gp.Position == 0;
        }

        // 值类型标量字段（Vector2/Vector3/自定义 struct）→ 泛型 Read<T>(out T)
        private MethodReference FindGenericValueRead(TypeDefinition bufferType, TypeReference fieldType, ModuleDefinition module)
        {
            var resolved = fieldType.Resolve();
            if (resolved == null || !resolved.IsValueType || resolved.IsEnum || resolved.IsPrimitive)
            {
                return null;
            }

            foreach (var method in bufferType.Methods)
            {
                if (method.Name != "Read" || !method.HasGenericParameters || method.Parameters.Count != 1)
                {
                    continue;
                }

                if (method.Parameters[0].ParameterType is ByReferenceType byRef &&
                    byRef.ElementType is GenericParameter gp &&
                    gp.Position == 0)
                {
                    var instance = new GenericInstanceMethod(module.ImportReference(method));
                    instance.GenericArguments.Add(module.ImportReference(fieldType));
                    return instance;
                }
            }

            return null;
        }

        private static MethodDefinition FindConfigCtor(TypeDefinition typeDefinition, string binaryBufferFullName)
        {
            foreach (var method in typeDefinition.Methods)
            {
                if (!method.IsConstructor || method.IsStatic || method.Parameters.Count != 2)
                {
                    continue;
                }

                if (method.Parameters[0].ParameterType.MetadataType == MetadataType.Int32 && method.Parameters[1].ParameterType.FullName == binaryBufferFullName)
                {
                    return method;
                }
            }

            return null;
        }

        private static bool IsEmptyCtor(MethodDefinition ctor)
        {
            var baseCalls = 0;
            foreach (var instruction in ctor.Body.Instructions)
            {
                var code = instruction.OpCode.Code;
                if (code == Code.Nop || code == Code.Ldarg_0 || code == Code.Ldarg_1 || code == Code.Ret)
                {
                    continue;
                }

                if ((code == Code.Call || code == Code.Callvirt) && instruction.Operand is MethodReference methodReference && methodReference.Name == ".ctor")
                {
                    baseCalls++;
                    continue;
                }

                return false;
            }

            return baseCalls == 1;
        }

        private void EmitConfigIdCtor(MethodDefinition ctor)
        {
            var objectType = moduleDefinition.ImportReference(typeof(object)).Resolve();
            var objectCtor = objectType?.Methods.FirstOrDefault(method => method.IsConstructor && !method.IsStatic && method.Parameters.Count == 0);
            var idField = ctor.DeclaringType.Fields.FirstOrDefault(field => field.Name == "ID");
            if (objectCtor == null || idField == null)
            {
                log.Error("Config ID constructor can not be generated.", ctor);
                return;
            }

            var body = ctor.Body;
            var ilProcessor = body.GetILProcessor();
            ilProcessor.Clear();
            body.Variables.Clear();
            body.ExceptionHandlers.Clear();

            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Call, moduleDefinition.ImportReference(objectCtor));
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldarg_1);
            ilProcessor.Emit(OpCodes.Stfld, idField);
            ilProcessor.Emit(OpCodes.Ret);
            body.Optimize();
        }

        private void EmitConfigCtor(MethodDefinition ctor, MethodReference configCtor, List<ConfigFieldRead> reads)
        {
            var body = ctor.Body;
            var ilProcessor = body.GetILProcessor();
            ilProcessor.Clear();
            body.Variables.Clear();
            body.ExceptionHandlers.Clear();

            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldarg_1);
            ilProcessor.Emit(OpCodes.Call, configCtor);

            VariableDefinition enumLocal = null;
            foreach (var read in reads)
            {
                var field = moduleDefinition.ImportReference(read.field);
                if (read.isEnum)
                {
                    if (enumLocal == null)
                    {
                        enumLocal = new VariableDefinition(moduleDefinition.TypeSystem.Int32);
                        body.Variables.Add(enumLocal);
                        body.InitLocals = true;
                    }

                    ilProcessor.Emit(OpCodes.Ldarg_2);
                    ilProcessor.Emit(OpCodes.Ldloca, enumLocal);
                    ilProcessor.Emit(OpCodes.Call, read.readMethod);
                    ilProcessor.Emit(OpCodes.Ldarg_0);
                    ilProcessor.Emit(OpCodes.Ldloc, enumLocal);
                    ilProcessor.Emit(OpCodes.Stfld, field);
                }
                else
                {
                    ilProcessor.Emit(OpCodes.Ldarg_2);
                    ilProcessor.Emit(OpCodes.Ldarg_0);
                    ilProcessor.Emit(OpCodes.Ldflda, field);
                    ilProcessor.Emit(OpCodes.Call, read.readMethod);
                }
            }

            ilProcessor.Emit(OpCodes.Ret);
            body.Optimize();
        }

        private readonly struct ConfigFieldRead
        {
            public readonly FieldDefinition field;
            public readonly MethodReference readMethod;
            public readonly bool isEnum;

            public ConfigFieldRead(FieldDefinition field, MethodReference readMethod, bool isEnum)
            {
                this.field = field;
                this.readMethod = readMethod;
                this.isEnum = isEnum;
            }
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