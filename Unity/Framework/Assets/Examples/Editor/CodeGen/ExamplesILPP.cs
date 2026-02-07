using System;
using System.Collections.Generic;
using Examples.Lockstep;
using Framework.CodeGen;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
using Unity.CompilationPipeline.Common.ILPostProcessing;
using ILogger = Framework.CodeGen.ILogger;
using Logger = Framework.CodeGen.Logger;

namespace Examples.CodeGen
{
    public class ExamplesILPP : ILPostProcessor
    {
        private const string ExamplesRuntime_Assembly_Name = "Examples.Runtime";

        private AssemblyDefinition assemblyDefinition;
        private ModuleDefinition moduleDefinition;
        private IAssemblyResolver assemblyResolver;
        private readonly ILogger log = Logger.Create();

        private static readonly string messageAttributeAttribute_FullName = typeof(MessageAttribute).FullName;
        private static readonly string messageHandlerAttribitue_FullName = typeof(MessageHandlerAttribute).FullName;
        
        private const string MessageTypeHelper_Name = nameof(MessageTypeHelper);
        private TypeDefinition messageTypeHelper_TypeDefinition;
        
        private string messageTypeHelper_TypeCodes_Name = nameof(MessageTypeHelper.typeCodes);
        private FieldReference messageTypeHelper_TypeCodes_FieldReference;
        
        private string messageTypeHelper_CodeTypes_Name = nameof(MessageTypeHelper.codeTypes);
        private FieldReference messageTypeHelper_CodeTypes_FieldReference;
        
        private string messageTypeHelper_HandlerTypes_Name = nameof(MessageTypeHelper.handlerTypes);
        private FieldReference messageTypeHelper_HandlerTypes_FieldReference;
        
        private const string MessageTypeHelper_Init_Name = nameof(MessageTypeHelper.Init);
        private MethodDefinition messageTypeHelper_Init_MethodDefinition;

        private const string CommandTypeHelper_Name = nameof(CommandTypeHelper);
        private static readonly string CommandAttribute_FullName = typeof(CommandAttribute).FullName;

        private const string CommandTypeHelper_CodeTypes_Name = nameof(CommandTypeHelper.codeTypes);
        private FieldReference commandTypeHelper_CodeTypes_FieldReference;

        private const string CommandTypeHelper_TypeCodes_Name = nameof(CommandTypeHelper.typeCodes);
        private FieldReference commandTypeHelper_TypeCodes_FieldReference;
        
        private const string CommandTypeHelper_Init_Name = nameof(CommandTypeHelper.Init);
        private MethodDefinition commandTypeHelper_Init_MethodDefinition;

        private MethodReference dictionary_TypeUshort_Ctor_MethodReference;
        private MethodReference dictionary_TypeUshort_Add_MethodReference;
        
        private MethodReference dictionary_UshortType_Ctor_MethodReference;
        private MethodReference dictionary_UshortType_Add_MethodReference;

        private MethodReference type_RuntimeTypeHandle_MethodReference;

        private TypeReference singleton_TypeReference;
        private MethodReference singleton_SetupInstance_MethodReference; 
        private static string GameDatabase_FullName = typeof(GameDatabase<>).FullName;
        
        private const string GameDatabaseContainer_Name = nameof(GameDatabaseContainer);
        private const string GameDatabaseContainer_SetupInstances_Name = nameof(GameDatabaseContainer.SetupInstances);
        private MethodDefinition gameDatabaseContainer_SetupInstances_MethodDefinition;

        public override ILPostProcessor GetInstance()
        {
            
            return this;
        }

        public override bool WillProcess(ICompiledAssembly compiledAssembly)
        {
            return compiledAssembly.Name == ExamplesRuntime_Assembly_Name;
        }

        public override ILPostProcessResult Process(ICompiledAssembly compiledAssembly)
        {
            log.Clear();
            assemblyDefinition = CodeGenHelpers.ReadAssemblyDefinition(compiledAssembly, out assemblyResolver);
            moduleDefinition = assemblyDefinition.MainModule;
            if (moduleDefinition != null)
            {
                ImportReferences();
                ProcessTypes();
                ProcessGameDatabase();
                ProcessAccess();
            }
            
            return CodeGenHelpers.WriteAssemblyDefinition(assemblyDefinition, log.messages);
        }

        private void ImportReferences()
        {
            //var baseModule = assemblyDefinition.FindBaseModule("Framework.Core.Game.dll", assemblyResolver);
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (messageTypeHelper_TypeDefinition == null && typeDefinition.Name == MessageTypeHelper_Name)
                {
                    messageTypeHelper_TypeDefinition = typeDefinition;
                    foreach (var methodDefinition in typeDefinition.Methods)
                    {
                        if (methodDefinition.Name == MessageTypeHelper_Init_Name)
                        {
                            messageTypeHelper_Init_MethodDefinition = methodDefinition;
                            break;
                        }
                    }

                    foreach (var fieldDefinition in typeDefinition.Fields)
                    {
                        if (messageTypeHelper_TypeCodes_FieldReference == null && fieldDefinition.Name == messageTypeHelper_TypeCodes_Name)
                        {
                            messageTypeHelper_TypeCodes_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                        }
                        else if (messageTypeHelper_CodeTypes_FieldReference == null && fieldDefinition.Name == messageTypeHelper_CodeTypes_Name)
                        {
                            messageTypeHelper_CodeTypes_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                        }
                        else if (messageTypeHelper_HandlerTypes_FieldReference == null && fieldDefinition.Name == messageTypeHelper_HandlerTypes_Name)
                        {
                            messageTypeHelper_HandlerTypes_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                        }
                    }
                }
                else if (commandTypeHelper_Init_MethodDefinition == null && typeDefinition.Name == CommandTypeHelper_Name)
                {
                    foreach (var methodDefinition in typeDefinition.Methods)
                    {
                        if (methodDefinition.Name == CommandTypeHelper_Init_Name)
                        {
                            commandTypeHelper_Init_MethodDefinition = methodDefinition;
                            break;
                        }
                    }

                    foreach (var fieldDefinition in typeDefinition.Fields)
                    {
                        if (commandTypeHelper_TypeCodes_FieldReference == null && fieldDefinition.Name == CommandTypeHelper_TypeCodes_Name)
                        {
                            commandTypeHelper_TypeCodes_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                        }
                        else if (commandTypeHelper_CodeTypes_FieldReference == null && fieldDefinition.Name == CommandTypeHelper_CodeTypes_Name)
                        {
                            commandTypeHelper_CodeTypes_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                        }
                    }
                }
                else if (gameDatabaseContainer_SetupInstances_MethodDefinition == null && typeDefinition.Name == GameDatabaseContainer_Name)
                {
                    foreach (var methodDefinition in typeDefinition.Methods)
                    {
                        if (methodDefinition.Name == GameDatabaseContainer_SetupInstances_Name)
                        {
                            gameDatabaseContainer_SetupInstances_MethodDefinition = methodDefinition;
                            break;
                        }
                    }
                }
            }

            var typeTypeDefinition = moduleDefinition.ImportReference(typeof(Type)).Resolve();
            foreach (var methodDefinition in typeTypeDefinition.Methods)
            {
                if (methodDefinition.Name == nameof(Type.GetTypeFromHandle))
                {
                    type_RuntimeTypeHandle_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                }
            }
            
            singleton_TypeReference = moduleDefinition.ImportReference(typeof(Framework.Core.Singleton<>));
            foreach (var method in singleton_TypeReference.Resolve().Methods)
            {
                if (method.Name == "SetupInstance")
                {
                    singleton_SetupInstance_MethodReference = moduleDefinition.ImportReference(method);
                    break;
                }
            }

            var dictionary_TypeUshort_Type = typeof(Dictionary<Type, ushort>);

            dictionary_TypeUshort_Ctor_MethodReference = moduleDefinition.ImportReference(dictionary_TypeUshort_Type.GetConstructor(new Type[] { typeof(int) }));
            dictionary_TypeUshort_Add_MethodReference = moduleDefinition.ImportReference(dictionary_TypeUshort_Type.GetMethod(nameof(Dictionary<Type, ushort>.Add), new Type[] { typeof(Type), typeof(ushort) }));

            var dictionary_UshortType_Type = typeof(Dictionary<ushort, Type>);
            dictionary_UshortType_Ctor_MethodReference = moduleDefinition.ImportReference(dictionary_UshortType_Type.GetConstructor(new Type[] { typeof(int) }));
            dictionary_UshortType_Add_MethodReference = moduleDefinition.ImportReference(dictionary_UshortType_Type.GetMethod(nameof(Dictionary<ushort, Type>.Add), new Type[] { typeof(ushort), typeof(Type) }));
        }

        private void ProcessTypes()
        {
            var messageTypes = new List<TypeCodeInfo>();
            var handlerTypes = new List<TypeCodeInfo>();
            var commandTypes = new List<TypeCodeInfo>();
            
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (!typeDefinition.IsClass || typeDefinition.IsAbstract || typeDefinition.IsInterface || !typeDefinition.HasCustomAttributes)
                {
                    continue;
                }

                var attributes = typeDefinition.CustomAttributes;
                foreach (var attribute in attributes)
                {
                    if (!attribute.TryGetField(nameof(CodeAttribute.code), out ushort code))
                    {
                        continue;
                    }
                    
                    var attributeType = attribute.AttributeType.Resolve();
                    if (attributeType.Is(messageAttributeAttribute_FullName))
                    {
                        var info = new TypeCodeInfo { typeReference = moduleDefinition.ImportReference(typeDefinition), code = code };
                        messageTypes.Add(info);
                    }
                    else if (attributeType.Is(messageHandlerAttribitue_FullName))
                    {
                        var info = new TypeCodeInfo { typeReference = moduleDefinition.ImportReference(typeDefinition), code = code };
                        handlerTypes.Add(info);
                    }
                    else if (attributeType.Is(CommandAttribute_FullName))
                    {
                        var info = new TypeCodeInfo { typeReference = moduleDefinition.ImportReference(typeDefinition), code = code };
                        commandTypes.Add(info);                     
                    }
                }
            }

            var messageTypeHelper_GenerateInit_MethodDefinition = new MethodDefinition("__ILPost_Generate_Init", MethodAttributes.Private | MethodAttributes.HideBySig | MethodAttributes.Static, moduleDefinition.TypeSystem.Void);
            messageTypeHelper_TypeDefinition.Methods.Add(messageTypeHelper_GenerateInit_MethodDefinition);
            
            var messageTypeHelper_GenerateInit_Reference = moduleDefinition.ImportReference(messageTypeHelper_GenerateInit_MethodDefinition);
            var ilProcessor = messageTypeHelper_Init_MethodDefinition.Body.GetILProcessor();
            var instruction = ilProcessor.Body.Instructions[ilProcessor.Body.Instructions.Count - 1];
            ilProcessor.InsertBefore(instruction, ilProcessor.Create(OpCodes.Call, messageTypeHelper_GenerateInit_Reference));

            ilProcessor = messageTypeHelper_GenerateInit_MethodDefinition.Body.GetILProcessor();
            ilProcessor.Clear();
            
            GenerateDictionaryIL(ilProcessor, messageTypes.Count, dictionary_TypeUshort_Ctor_MethodReference, messageTypeHelper_TypeCodes_FieldReference);
            GenerateDictionaryIL(ilProcessor, messageTypes.Count, dictionary_UshortType_Ctor_MethodReference, messageTypeHelper_CodeTypes_FieldReference);

            foreach (var info in messageTypes)
            {
                GenerateTypeCodeIL(ilProcessor, info, messageTypeHelper_TypeCodes_FieldReference);
                GenerateCodeTypeIL(ilProcessor, info, messageTypeHelper_CodeTypes_FieldReference);
            }

            GenerateDictionaryIL(ilProcessor, handlerTypes.Count, dictionary_UshortType_Ctor_MethodReference, messageTypeHelper_HandlerTypes_FieldReference);

            foreach (var info in handlerTypes)
            {
                GenerateCodeTypeIL(ilProcessor, info, messageTypeHelper_HandlerTypes_FieldReference);
            }
            
            ilProcessor.Emit(OpCodes.Ret);
            
            ilProcessor = commandTypeHelper_Init_MethodDefinition.Body.GetILProcessor();
            ilProcessor.Clear();

            GenerateDictionaryIL(ilProcessor, commandTypes.Count, dictionary_TypeUshort_Ctor_MethodReference, commandTypeHelper_TypeCodes_FieldReference);
            GenerateDictionaryIL(ilProcessor, commandTypes.Count, dictionary_UshortType_Ctor_MethodReference, commandTypeHelper_CodeTypes_FieldReference);

            foreach (var info in commandTypes)
            {
                GenerateTypeCodeIL(ilProcessor, info, commandTypeHelper_TypeCodes_FieldReference);
                GenerateCodeTypeIL(ilProcessor, info, commandTypeHelper_CodeTypes_FieldReference);
            }
            
            ilProcessor.Emit(OpCodes.Ret);
        }

        private void ProcessGameDatabase()
        {
            var body = gameDatabaseContainer_SetupInstances_MethodDefinition.Body;
            var ilProcessor = body.GetILProcessor();
            ilProcessor.RemoveAt(body.Instructions.Count - 1);
            
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (!typeDefinition.IsClass || typeDefinition.IsAbstract || typeDefinition.IsInterface || !typeDefinition.Is(GameDatabase_FullName))
                {
                    continue;
                }
            
                var typeReference = moduleDefinition.ImportReference(typeDefinition);
                var singletonInstance = singleton_TypeReference.MakeGenericInstanceType(typeReference);
                
                var instantiatedMethod = new MethodReference(singleton_SetupInstance_MethodReference.Name, singleton_SetupInstance_MethodReference.ReturnType, singletonInstance)
                {
                    HasThis = singleton_SetupInstance_MethodReference.HasThis,
                    CallingConvention = singleton_SetupInstance_MethodReference.CallingConvention
                };
                
            
                ilProcessor.Emit(OpCodes.Call, instantiatedMethod);
                ilProcessor.Emit(OpCodes.Pop);
            }
            
            ilProcessor.Emit(OpCodes.Ret);
            
            body.OptimizeMacros();
        }
        
        private void ProcessAccess()
        {
            messageTypeHelper_TypeCodes_FieldReference.Resolve().IsPrivate = true;
            messageTypeHelper_CodeTypes_FieldReference.Resolve().IsPrivate = true;
            messageTypeHelper_HandlerTypes_FieldReference.Resolve().IsPrivate = true;
            commandTypeHelper_TypeCodes_FieldReference.Resolve().IsPrivate = true;
            commandTypeHelper_CodeTypes_FieldReference.Resolve().IsPrivate = true;
            gameDatabaseContainer_SetupInstances_MethodDefinition.IsPrivate = true;
        }
        
        private static void GenerateDictionaryIL(ILProcessor ilProcessor, int count, MethodReference methodReference, FieldReference fieldReference)
        {
            ilProcessor.Emit(OpCodes.Nop);
            ilProcessor.Emit(OpCodes.Ldc_I4, count);
            ilProcessor.Emit(OpCodes.Newobj, methodReference);
            ilProcessor.Emit(OpCodes.Stsfld, fieldReference);
        }

        private void GenerateTypeCodeIL(ILProcessor ilProcessor, TypeCodeInfo info, FieldReference fieldReference)
        {
            ilProcessor.Emit(OpCodes.Nop);
            ilProcessor.Emit(OpCodes.Ldsfld, fieldReference);
            ilProcessor.Emit(OpCodes.Ldtoken, info.typeReference);
            ilProcessor.Emit(OpCodes.Call, type_RuntimeTypeHandle_MethodReference);
            ilProcessor.Emit(OpCodes.Ldc_I4, info.code);
            ilProcessor.Emit(OpCodes.Callvirt, dictionary_TypeUshort_Add_MethodReference);
            ilProcessor.Emit(OpCodes.Nop);
        }
        
        private void GenerateCodeTypeIL(ILProcessor ilProcessor, TypeCodeInfo info, FieldReference fieldReference)
        {
            ilProcessor.Emit(OpCodes.Ldsfld, fieldReference);
            ilProcessor.Emit(OpCodes.Ldc_I4, info.code);
            ilProcessor.Emit(OpCodes.Ldtoken, info.typeReference);
            ilProcessor.Emit(OpCodes.Call, type_RuntimeTypeHandle_MethodReference);
            ilProcessor.Emit(OpCodes.Callvirt, dictionary_UshortType_Add_MethodReference);
            ilProcessor.Emit(OpCodes.Nop);
        }
        
        private struct TypeCodeInfo
        {
            public TypeReference typeReference;
            public ushort code;
        }
    }
}