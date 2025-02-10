using System;
using System.Collections.Generic;
using Framework.CodeGen;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
using Unity.CompilationPipeline.Common.ILPostProcessing;

namespace Examples.CodeGen
{
    public class MessageILPP : ILPostProcessor
    {
        private const string ExamplesRuntime_Assembly_Name = "Examples.Runtime";

        private AssemblyDefinition assemblyDefinition;
        private ModuleDefinition moduleDefinition;
        private IAssemblyResolver assemblyResolver;
        private readonly ILogger log = Logger.Create();

        private static readonly string messageAttributeAttribute_FullName = typeof(MessageAttribute).FullName;
        private static readonly string messageHandlerAttribitue_FullName = typeof(MessageHandlerAttribute).FullName;

        private const string messageTypeHelper_Name = nameof(MessageTypeHelper);
        
        private string messageTypeHelper_TypeCodes_Name = nameof(MessageTypeHelper.typeCodes);
        private FieldReference messageTypeHelper_TypeCodes_FieldReference;
        
        private string messageTypeHelper_CodeTypes_Name = nameof(MessageTypeHelper.codeTypes);
        private FieldReference messageTypeHelper_CodeTypes_FieldReference;
        
        private string messageTypeHelper_HandlerTypes_Name = nameof(MessageTypeHelper.handlerTypes);
        private FieldReference messageTypeHelper_HandlerTypes_FieldReference;
        
        private const string messageTypeHelper_Init_Name = nameof(MessageTypeHelper.Init);
        private MethodReference messageTypeHelper_Init_MethodReference;

        private MethodReference dictionary_TypeUshort_Ctor_MethodReference;
        private MethodReference dictionary_TypeUshort_Add_MethodReference;
        
        private MethodReference dictionary_UshortType_Ctor_MethodReference;
        private MethodReference dictionary_UshortType_Add_MethodReference;

        private MethodReference type_RuntimeTypeHandle_MethodReference;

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
                ProcessMessages();
            }
            
            return CodeGenHelpers.WriteAssemblyDefinition(assemblyDefinition, log.messages);
        }

        private void ImportReferences()
        {
            //var baseModule = assemblyDefinition.FindBaseModule("Framework.Core.Game.dll", assemblyResolver);
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (messageTypeHelper_Init_MethodReference == null && typeDefinition.Name == messageTypeHelper_Name)
                {
                    foreach (var methodDefinition in typeDefinition.Methods)
                    {
                        if (methodDefinition.Name == messageTypeHelper_Init_Name)
                        {
                            messageTypeHelper_Init_MethodReference = moduleDefinition.ImportReference(methodDefinition);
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

            var dictionary_TypeUshort_Type = typeof(Dictionary<Type, ushort>);

            dictionary_TypeUshort_Ctor_MethodReference = moduleDefinition.ImportReference(dictionary_TypeUshort_Type.GetConstructor(new Type[] { typeof(int) }));
            dictionary_TypeUshort_Add_MethodReference = moduleDefinition.ImportReference(dictionary_TypeUshort_Type.GetMethod("Add", new Type[] { typeof(Type), typeof(ushort) }));

            var dictionary_UshortType_Type = typeof(Dictionary<ushort, Type>);
            dictionary_UshortType_Ctor_MethodReference = moduleDefinition.ImportReference(dictionary_UshortType_Type.GetConstructor(new Type[] { typeof(int) }));
            dictionary_UshortType_Add_MethodReference = moduleDefinition.ImportReference(dictionary_UshortType_Type.GetMethod("Add", new Type[] { typeof(ushort), typeof(Type) }));
        }

        private void ProcessMessages()
        {
            var messageTypes = new List<MessageInfo>();
            var handlerTypes = new List<MessageInfo>();
            
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (!typeDefinition.IsClass || !typeDefinition.HasCustomAttributes)
                {
                    continue;
                }

                var attributes = typeDefinition.CustomAttributes;
                foreach (var attribute in attributes)
                {
                    var code = attribute.GetField("code", (ushort)0);
                    if (code == 0)
                    {
                        continue;
                    }
                    
                    var attributeType = attribute.AttributeType.Resolve();
                    if (attributeType.Is(messageAttributeAttribute_FullName))
                    {
                        var info = new MessageInfo { typeReference = moduleDefinition.ImportReference(typeDefinition), code = code };
                        messageTypes.Add(info);
                    }
                    else if (attributeType.Is(messageHandlerAttribitue_FullName))
                    {
                        var info = new MessageInfo { typeReference = moduleDefinition.ImportReference(typeDefinition), code = code };

                        handlerTypes.Add(info);
                    }
                }
            }

            var methodDefinition = messageTypeHelper_Init_MethodReference.Resolve();
            var ilProcessor = methodDefinition.Body.GetILProcessor();
            ilProcessor.Clear();

            ilProcessor.Emit(OpCodes.Nop);
            ilProcessor.Emit(OpCodes.Ldc_I4, messageTypes.Count);
            ilProcessor.Emit(OpCodes.Newobj, dictionary_TypeUshort_Ctor_MethodReference);
            ilProcessor.Emit(OpCodes.Stsfld, messageTypeHelper_TypeCodes_FieldReference);

            ilProcessor.Emit(OpCodes.Nop);
            ilProcessor.Emit(OpCodes.Ldc_I4, messageTypes.Count);
            ilProcessor.Emit(OpCodes.Newobj, dictionary_UshortType_Ctor_MethodReference);
            ilProcessor.Emit(OpCodes.Stsfld, messageTypeHelper_CodeTypes_FieldReference);

            foreach (var info in messageTypes)
            {
                ilProcessor.Emit(OpCodes.Nop);
                ilProcessor.Emit(OpCodes.Ldsfld, messageTypeHelper_TypeCodes_FieldReference);
                ilProcessor.Emit(OpCodes.Ldtoken, info.typeReference);
                ilProcessor.Emit(OpCodes.Call, type_RuntimeTypeHandle_MethodReference);
                ilProcessor.Emit(OpCodes.Ldc_I4, info.code);
                ilProcessor.Emit(OpCodes.Callvirt, dictionary_TypeUshort_Add_MethodReference);
                ilProcessor.Emit(OpCodes.Nop);
                    
                ilProcessor.Emit(OpCodes.Ldsfld, messageTypeHelper_CodeTypes_FieldReference);
                ilProcessor.Emit(OpCodes.Ldc_I4, info.code);
                ilProcessor.Emit(OpCodes.Ldtoken, info.typeReference);
                ilProcessor.Emit(OpCodes.Call, type_RuntimeTypeHandle_MethodReference);
                ilProcessor.Emit(OpCodes.Callvirt, dictionary_UshortType_Add_MethodReference);
                ilProcessor.Emit(OpCodes.Nop);
            }

            ilProcessor.Emit(OpCodes.Nop);
            ilProcessor.Emit(OpCodes.Ldc_I4, handlerTypes.Count);
            ilProcessor.Emit(OpCodes.Newobj, dictionary_UshortType_Ctor_MethodReference);
            ilProcessor.Emit(OpCodes.Stsfld, messageTypeHelper_HandlerTypes_FieldReference);
            
            foreach (var info in handlerTypes)
            {
                ilProcessor.Emit(OpCodes.Ldsfld, messageTypeHelper_HandlerTypes_FieldReference);
                ilProcessor.Emit(OpCodes.Ldc_I4, info.code);
                ilProcessor.Emit(OpCodes.Ldtoken, info.typeReference);
                ilProcessor.Emit(OpCodes.Call, type_RuntimeTypeHandle_MethodReference);
                ilProcessor.Emit(OpCodes.Callvirt, dictionary_UshortType_Add_MethodReference);
                ilProcessor.Emit(OpCodes.Nop);
            }
            
            ilProcessor.Emit(OpCodes.Ret);
        }
        
        private struct MessageInfo
        {
            public TypeReference typeReference;
            public ushort code;
        }
    }
}