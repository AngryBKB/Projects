using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.CodeGen;
using Framework.Hash;
using Framework.Netcode;
using Framework.Serialization;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
using Mono.Collections.Generic;
using Unity.CompilationPipeline.Common.ILPostProcessing;
using UnityEngine;
using ILogger = Framework.CodeGen.ILogger;

public class NetcodeILPP : ILPostProcessor
{
    private bool isFrameworkNetcodeAssembly;
    private AssemblyDefinition assemblyDefinition;
    private ModuleDefinition moduleDefinition;
    private IAssemblyResolver assemblyResolver;
    private ModuleDefinition netcodeModuleDefinition;
    
    private readonly ILogger log = new ILPostProcessorLogger();

    private TypeReference networkManager_TypeReference;
    private MethodReference networkManager_GetIsServer_MethodReference;
    private MethodReference networkManager_GetIsClient_MethodReference;
    private MethodReference networkManager_GetIsListening_MethodReference;
    
    private TypeReference networkBehaivour_TypeReference;
    private const string NetworkBehaivour_InitializeVariables_Name = nameof(NetworkBehaviour.InitializeVariables);
    private const string NetworkBehaivour_InitializeRpcs_Name = nameof(NetworkBehaviour.InitializeRpcs);
    private const string NetworkBehaivour_GetHash_Name = nameof(NetworkBehaviour.GetHash);
    private MethodDefinition networkBehaviour_InitializeVariables_MethodDefinition;
    private MethodDefinition networkBehaviour_InitializeRpcs_MethodDefinition;
    private MethodDefinition networkBehaviour_GetHash_MethodDefinition;
    private FieldReference networkBehaivour_networkVariables_FieldReference;
    private FieldReference networkBehaivour_rpcStage_FieldReference;
    private MethodReference networkBehaviour_GetNetworkManager_MethodReference;
    private FieldReference networkBehaviour_NetworkObject_FieldReference;
    private FieldReference networkBehaviour_RpcContext_FieldReference;
    private MethodReference networkBehaviour_StartClientRpc_MethodReference;
    private MethodReference networkBehaviour_EndClientRpc_MethodReference;
    private MethodReference networkBehaviour_StartServerRpc_MethodReference;
    private MethodReference networkBehaviour_EndServerRpc_MethodReference;

    private TypeDefinition networkBehaviour_RpcContext_TypeDefinition;
    private FieldReference networkBehaviour_RpcContext_SendConnection_FieldReference;
    private MethodReference networkBehaviour_RpcContext_Clear_MethodReference;

    private TypeReference networkObject_TypeReference;
    private MethodReference networkObject_GetOwnerConnection_MethodReference;
    private MethodReference networkObject_GetIsOwned_MethodReference;
    
    private TypeReference networkConnection_TypeReference;

    private TypeReference clientRpcAttribute_TypeRefrence;
    private TypeReference serverRpcAttribute_TypeRefrence;

    private TypeReference bufferWriter_TypeReference;
    private TypeReference bufferReader_TypeReference;

    private MethodReference rpcMessageHelpers_RegisterRpcReceiveHandler_MethodReference;
    private MethodReference rpcMessageHelpers_RpcReceiveHandlerDelegateCtor_MethodReference;
    
    private TypeReference networkVariableBase_TypeReference;
    private MethodReference networkVariableBase_Initialize_MethodReference;
    
    private TypeReference networkVariable_TypeReference;
    private TypeReference inetworkVariableSerializer_TypeReference;
    private TypeDefinition networkVariableSerialization_TypeDefinition;
    private TypeReference networkVariableSerialization_TypeReference;
    private MethodReference unmanagedNetworkVariableSerializer_Ctor_MethodReference;

    private MethodReference list_NetworkVariableBase_Add_MethodReference;
    private MethodReference debug_LogError1_MethodReference;
    private MethodReference debug_LogError2_MethodReference;
    
    private const string Framework_Netcode_Assembly_Name = "Framework.Netcode";
    private const string Framework_Netcode_Module_Name = "Framework.Netcode.dll";

    private MethodReference bufferWriter_WriteByte_MethodReference;
    private MethodReference bufferWriter_WriteUnmanaged_MethodReference;
    private MethodReference bufferWriter_WriteUnmanagedArray_MethodReference;
    private MethodReference bufferWriter_WriteArraySegment_MethodReference;
    //private MethodReference bufferWriter_WriteNativeArray_MethodReference;
    private MethodReference bufferWriter_WriteString_MethodReference;
    private MethodReference bufferWriter_WriteByteArray_MethodReference;
    
    private MethodReference bufferReader_ReadByte_MethodReference;
    private MethodReference bufferReader_ReadUnmanaged_MethodReference;
    private MethodReference bufferReader_ReadUnmanagedArray_MethodReference;
    private MethodReference bufferReader_ReadArraySegment_MethodReference;
    //private MethodReference bufferReader_ReadNativeArray_MethodReference;
    private MethodReference bufferReader_ReadString_MethodReference;
    private MethodReference bufferReader_ReadByteArray_MethodReference;

    private TypeReference arraySegment_TypeReference;

    private readonly List<MethodDefinition> bufferWriterExtendMethods = new List<MethodDefinition>();
    private readonly Dictionary<string, MethodReference> generatedBufferWriteMethods = new Dictionary<string, MethodReference>();
    
    private readonly List<MethodDefinition> bufferReaderExtendMethods = new List<MethodDefinition>();
    private readonly Dictionary<string, MethodReference> generatedBufferReadMethods = new Dictionary<string, MethodReference>();

    private readonly HashSet<TypeReference> networkVariableArgumentTypes = new HashSet<TypeReference>();

    public override ILPostProcessor GetInstance()
    {
        return this;
    }

    public override bool WillProcess(ICompiledAssembly compiledAssembly)
    {
        return compiledAssembly.Name == Framework_Netcode_Assembly_Name || compiledAssembly.References.Any(file => Path.GetFileNameWithoutExtension(file) == Framework_Netcode_Assembly_Name);
    }

    public override ILPostProcessResult Process(ICompiledAssembly compiledAssembly)
    {
        isFrameworkNetcodeAssembly = compiledAssembly.Name == Framework_Netcode_Assembly_Name;
        assemblyDefinition = CodeGenHelpers.ReadAssemblyDefinition(compiledAssembly, out assemblyResolver);
        moduleDefinition = assemblyDefinition.MainModule;
        if (moduleDefinition != null)
        {
            netcodeModuleDefinition = assemblyDefinition.FindBaseModule(Framework_Netcode_Module_Name, assemblyResolver);
            if (netcodeModuleDefinition != null)
            {
                ImportReferences();

                CollectBufferReadWriteMethods();
                ProcessNetworkBehaviours();
                ProcessNetworkMessageSerializations();

                ProcessAccess();
            }
        }

        return CodeGenHelpers.WriteAssemblyDefinition(assemblyDefinition, log.messages);
    }
    
    private void ImportReferences()
    {
        var networkVariable_FullName = typeof(NetworkVariable<>).FullName;
        var inetworkVariableSerializer_FullName = typeof(INetworkVariableSerializer<>).FullName;
        var networkVariableSerialization_FullName = typeof(NetworkVariableSerialization<>).FullName;
        var unmanagedNetworkVariableSerializer_FullName = typeof(UnmanagedNetworkVariableSerializer<>).FullName;
        
        foreach (var typeDefinition in netcodeModuleDefinition.GetAllTypes())
        {
            var name = typeDefinition.Name;
            if (networkManager_TypeReference == null && name == nameof(NetworkManager))
            {
                networkManager_TypeReference = moduleDefinition.ImportReference(typeDefinition);

                foreach (var propertyDefinition in typeDefinition.Properties)
                {
                    switch (propertyDefinition.Name)
                    {
                        case nameof(NetworkManager.isListening):
                            networkManager_GetIsListening_MethodReference = moduleDefinition.ImportReference(propertyDefinition.GetMethod);
                            break;
                        case nameof(NetworkManager.isServer):
                            networkManager_GetIsServer_MethodReference = moduleDefinition.ImportReference(propertyDefinition.GetMethod);
                            break;
                        case nameof(NetworkManager.isClient):
                            networkManager_GetIsClient_MethodReference = moduleDefinition.ImportReference(propertyDefinition.GetMethod);
                            break;
                    }
                }
            }
            else if (networkObject_TypeReference == null && name == nameof(NetworkObject))
            {
                networkObject_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                
                foreach (var propertyDefinition in typeDefinition.Properties)
                {
                    switch (propertyDefinition.Name)
                    {
                        case nameof(NetworkObject.ownerConnection):
                            networkObject_GetOwnerConnection_MethodReference = moduleDefinition.ImportReference(propertyDefinition.GetMethod);
                            break;
                        case nameof(NetworkObject.isOwned):
                            networkObject_GetIsOwned_MethodReference = moduleDefinition.ImportReference(propertyDefinition.GetMethod);
                            break;
                    }
                }
            }
            else if (networkBehaivour_TypeReference == null && name == nameof(NetworkBehaviour))
            {
                networkBehaivour_TypeReference = moduleDefinition.ImportReference(typeDefinition);

                foreach (var methodDefinition in typeDefinition.Methods)
                {
                    switch (methodDefinition.Name)
                    {
                        case NetworkBehaivour_InitializeVariables_Name:
                            networkBehaviour_InitializeVariables_MethodDefinition = methodDefinition;
                            break;
                        case nameof(NetworkBehaviour.InitializeRpcs):
                            networkBehaviour_InitializeRpcs_MethodDefinition = methodDefinition;
                            break;
                        case nameof(NetworkBehaviour.StartClientRpc):
                            networkBehaviour_StartClientRpc_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                            break;
                        case nameof(NetworkBehaviour.EndClientRpc):
                            networkBehaviour_EndClientRpc_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                            break;
                        case nameof(NetworkBehaviour.StartServerRpc):
                            networkBehaviour_StartServerRpc_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                            break;
                        case nameof(NetworkBehaviour.EndServerRpc):
                            networkBehaviour_EndServerRpc_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                            break;
                        case NetworkBehaivour_GetHash_Name:
                            networkBehaviour_GetHash_MethodDefinition = methodDefinition;
                            break;
                    }
                }

                foreach (var fieldDefinition in typeDefinition.Fields)
                {
                    switch (fieldDefinition.Name)
                    {
                        case nameof(NetworkBehaviour.networkVariables):
                            networkBehaivour_networkVariables_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                            break;
                        case nameof(NetworkBehaviour.rpcStage):
                            networkBehaivour_rpcStage_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                            break;
                        case nameof(NetworkBehaviour.owner):
                            networkBehaviour_NetworkObject_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                            break;
                        case nameof(NetworkBehaviour.rpcContext):
                            networkBehaviour_RpcContext_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                            break;
                    }
                }

                foreach (var propertyDefinition in typeDefinition.Properties)
                {
                    switch (propertyDefinition.Name)
                    {
                        case nameof(NetworkBehaviour.networkManager):
                            networkBehaviour_GetNetworkManager_MethodReference = moduleDefinition.ImportReference(propertyDefinition.GetMethod);
                            break;
                    }
                }
            }
            else if (networkBehaviour_RpcContext_TypeDefinition == null && name == nameof(NetworkBehaviour.RpcContext))
            {
                networkBehaviour_RpcContext_TypeDefinition = typeDefinition;
                
                foreach (var fieldDefinition in typeDefinition.Fields)
                {
                    switch (fieldDefinition.Name)
                    {
                        case nameof(NetworkBehaviour.RpcContext.sendConnection):
                            networkBehaviour_RpcContext_SendConnection_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                            break;
                    }
                }

                foreach (var methodDefinition in typeDefinition.Methods)
                {
                    switch (methodDefinition.Name)
                    {
                        case nameof(NetworkBehaviour.RpcContext.Clear):
                            networkBehaviour_RpcContext_Clear_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                            break;
                    }
                }
            }
            else if (networkVariableBase_TypeReference == null && name == nameof(NetworkVariableBase))
            {
                networkVariableBase_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                networkVariableBase_Initialize_MethodReference = moduleDefinition.ImportReference(typeDefinition.FindMethod(nameof(NetworkVariableBase.Initialize)));
            }
            else if (networkVariable_TypeReference == null && typeDefinition.FullName == networkVariable_FullName)
            {
                networkVariable_TypeReference = moduleDefinition.ImportReference(typeDefinition);
            }
            else if (inetworkVariableSerializer_TypeReference == null && typeDefinition.FullName == inetworkVariableSerializer_FullName)
            {
                inetworkVariableSerializer_TypeReference = moduleDefinition.ImportReference(typeDefinition);
            }
            else if (networkVariableSerialization_TypeDefinition == null && typeDefinition.FullName == networkVariableSerialization_FullName)
            {
                networkVariableSerialization_TypeDefinition = typeDefinition;
                networkVariableSerialization_TypeReference = moduleDefinition.ImportReference(typeDefinition);
            }
            else if (unmanagedNetworkVariableSerializer_Ctor_MethodReference == null && typeDefinition.FullName == unmanagedNetworkVariableSerializer_FullName)
            {
                unmanagedNetworkVariableSerializer_Ctor_MethodReference = moduleDefinition.ImportReference(typeDefinition.FindCtor());
            }
            else if (clientRpcAttribute_TypeRefrence == null && name == nameof(ClientRpcAttribute))
            {
                clientRpcAttribute_TypeRefrence = moduleDefinition.ImportReference(typeDefinition);
            }
            else if (serverRpcAttribute_TypeRefrence == null && name == nameof(ServerRpcAttribute))
            {
                serverRpcAttribute_TypeRefrence = moduleDefinition.ImportReference(typeDefinition);
            }
            else if (networkConnection_TypeReference == null && name == nameof(NetworkConnection))
            {
                networkConnection_TypeReference = moduleDefinition.ImportReference(typeDefinition);
            }
            else if (rpcMessageHelpers_RegisterRpcReceiveHandler_MethodReference == null && name == nameof(RpcMessageHelpers))
            {
                rpcMessageHelpers_RegisterRpcReceiveHandler_MethodReference = moduleDefinition.ImportReference(typeDefinition.FindMethod(nameof(RpcMessageHelpers.RegisterRpcReceiveHandler)));
            }
            else if (rpcMessageHelpers_RpcReceiveHandlerDelegateCtor_MethodReference == null && name == nameof(RpcMessageHelpers.RpcReceiveHandler))
            {
                rpcMessageHelpers_RpcReceiveHandlerDelegateCtor_MethodReference = moduleDefinition.ImportReference(typeDefinition.FindCtor());
            }
        }

        bufferWriter_TypeReference = moduleDefinition.ImportReference(typeof(BufferWriter));
        bufferReader_TypeReference = moduleDefinition.ImportReference(typeof(BufferReader));
        
        list_NetworkVariableBase_Add_MethodReference = moduleDefinition.ImportReference(typeof(List<NetworkVariableBase>).GetMethod("Add"));

        var type = typeof(Debug);
        debug_LogError1_MethodReference = moduleDefinition.ImportReference(type.GetMethod("LogError", new Type[] { typeof(object) }));
        debug_LogError2_MethodReference = moduleDefinition.ImportReference(type.GetMethod("LogError", new Type[] { typeof(object), typeof(UnityEngine.Object) }));

        arraySegment_TypeReference = moduleDefinition.ImportReference(typeof(ArraySegment<>));
    }

    private void CollectBufferReadWriteMethods()
    {
        var typeDefinition = bufferWriter_TypeReference.Resolve();
        foreach (var methodDefinition in typeDefinition.Methods)
        {
            if (!methodDefinition.IsPublic || methodDefinition.Parameters.Count != 1)
            {
                continue;
            }
            
            if (methodDefinition.Name != nameof(BufferWriter.Write))
            {
                continue;
            }

            var parameter = methodDefinition.Parameters[0];
            //log.Warning(parameter.ParameterType.FullName);
            switch (parameter.ParameterType.FullName)
            {
                case "System.Byte":
                    bufferWriter_WriteByte_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                case "System.Byte[]":
                    bufferWriter_WriteByteArray_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                case "T&":
                    bufferWriter_WriteUnmanaged_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                case "T[]":
                    bufferWriter_WriteUnmanagedArray_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                case "System.ArraySegment`1<T>":
                    bufferWriter_WriteArraySegment_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                // case "Unity.Collections.NativeArray`1<T>":
                //     bufferWriter_WriteNativeArray_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                //     break;
                case "System.String":
                    bufferWriter_WriteString_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
            }
        }

        typeDefinition = bufferReader_TypeReference.Resolve();
        foreach (var methodDefinition in typeDefinition.Methods)
        {
            if (!methodDefinition.IsPublic || methodDefinition.Parameters.Count != 1)
            {
                continue;
            }
            
            if (methodDefinition.Name != nameof(BufferReader.Read))
            {
                continue;
            }

            var parameter = methodDefinition.Parameters[0];
            if (!parameter.IsOut)
            {
                continue;
            }
            
            //log.Warning(parameter.ParameterType.FullName);
            switch (parameter.ParameterType.FullName)
            {
                case "System.Byte&":
                    bufferReader_ReadByte_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                case "System.Byte[]&":
                    bufferReader_ReadByteArray_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                case "T&":
                    bufferReader_ReadUnmanaged_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                case "T[]&":
                    bufferReader_ReadUnmanagedArray_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                case "System.ArraySegment`1<T>&":
                    bufferReader_ReadArraySegment_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                // case "NativeArray`1":
                //     bufferReader_ReadNativeArray_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                //     break;
                case "System.String&":
                    bufferReader_ReadString_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
            }
        }

        CollectBufferExtendMethods();
    }

    private void CollectBufferExtendMethods()
    {
        var assemblies = new List<AssemblyDefinition>();
        assemblies.Add(assemblyDefinition);
        foreach (var assemblyNameReference in moduleDefinition.AssemblyReferences)
        {
            var assembly = assemblyResolver.Resolve(assemblyNameReference);
            if (assembly != null)
            {
                if (assembly.MainModule.AssemblyReferences.Any(name => name.Name == Framework_Netcode_Assembly_Name))
                {
                    assemblies.Add(assembly);
                }
            }
        }

        var extensionConstructor_MethodReference = moduleDefinition.ImportReference(typeof(ExtensionAttribute).GetConstructor(new Type[] { }));
        var extensionConstructor_MethodDefinition = extensionConstructor_MethodReference.Resolve();

        var voidDefinition = moduleDefinition.TypeSystem.Void.Resolve();
        
        foreach (var assembly in assemblies)
        {
            foreach (var module in assembly.Modules)
            {
                foreach (var typeDefinition in module.GetAllTypes())
                {
                    if (!typeDefinition.IsSealed || !typeDefinition.IsAbstract)
                    {
                        continue;
                    }

                    if (!typeDefinition.HasCustomAttributes)
                    {
                        continue;
                    }

                    foreach (var methodDefinition in typeDefinition.Methods)
                    {
                        if (!methodDefinition.IsStatic || methodDefinition.ReturnType.Resolve() != voidDefinition)
                        {
                            continue;
                        }
                        
                        if (!methodDefinition.HasCustomAttributes)
                        {
                            continue;
                        }

                        if (methodDefinition.CustomAttributes.All(customAttribute => customAttribute.Constructor.Resolve() != extensionConstructor_MethodDefinition))
                        {
                            continue;
                        }

                        var parameters = methodDefinition.Parameters;
                        if (parameters.Count != 3)
                        {
                            continue;
                        }

                        var parameter1 = parameters[1].ParameterType;
                        if (!parameter1.Is(networkManager_TypeReference))
                        {
                            continue;
                        }

                        var buffer = parameters[0].ParameterType;
                        if (buffer.Is(bufferWriter_TypeReference))
                        {
                            bufferWriterExtendMethods.Add(methodDefinition);
                        }
                        else if (buffer.Is(bufferReader_TypeReference) && parameters[2].ParameterType.IsByReference)
                        {
                            bufferReaderExtendMethods.Add(methodDefinition);
                        }
                    }
                }
            }
        }
    }

    private MethodReference GetBufferWriteMethod(TypeReference typeReference)
    {
        var typeDefinition = typeReference.Resolve();

        var fullname = string.Format("{0},{1}", typeReference.FullName, typeDefinition.Module.Assembly.FullName);
        if (generatedBufferWriteMethods.TryGetValue(fullname, out var methodReference))
        {
            return methodReference;
        }
        
        foreach (var methodDefinition in bufferWriterExtendMethods)
        {
            var parameter = methodDefinition.Parameters[2];
            var parameterType = parameter.ParameterType;
            if (parameter.IsIn)
            {
                parameterType = ((ByReferenceType)parameterType).ElementType;
            }
                
            if (parameterType.Resolve() == typeDefinition && parameterType.IsArray == typeDefinition.IsArray)
            {
                methodReference = moduleDefinition.ImportReference(methodDefinition);
                break;
            }
        }

        if (methodReference == null)
        {
            if (typeDefinition.IsArray)
            {
                var type = typeReference.GetElementType();
                if (type.IsByte())
                {
                    methodReference = bufferWriter_WriteByteArray_MethodReference;
                }

                if (type.IsStruct())
                {
                    var genericInstanceMethod = new GenericInstanceMethod(bufferWriter_WriteUnmanagedArray_MethodReference);
                    var genericInstanceType = (GenericInstanceType)typeReference;
                    genericInstanceMethod.GenericArguments.Add(genericInstanceType.GenericArguments[0]);
                
                    methodReference = genericInstanceMethod;
                }
            }
            else
            {
                if (typeDefinition.IsByte())
                {
                    methodReference = bufferWriter_WriteByte_MethodReference;
                }

                if (typeDefinition.IsString())
                {
                    methodReference = bufferWriter_WriteString_MethodReference;
                }

                if (typeDefinition.Is(arraySegment_TypeReference))
                {
                    var genericInstanceMethod = new GenericInstanceMethod(bufferWriter_WriteArraySegment_MethodReference);
                    var genericInstanceType = (GenericInstanceType)typeReference;
                    genericInstanceMethod.GenericArguments.Add(genericInstanceType.GenericArguments[0]);
                
                    methodReference = genericInstanceMethod;
                }
                else if (typeDefinition.IsValueType)
                {
                    var genericInstanceMethod = new GenericInstanceMethod(bufferWriter_WriteUnmanaged_MethodReference);
                    genericInstanceMethod.GenericArguments.Add(typeReference);

                    methodReference = genericInstanceMethod;
                }
            }
        }
        
        if (methodReference != null)
        {
            generatedBufferWriteMethods.Add(fullname, methodReference);
        }

        return methodReference;
    }

    private MethodReference GetBufferReadMethod(TypeReference typeReference)
    {
        var typeDefinition = typeReference.Resolve();

        var fullname = typeDefinition.FullName;
        if (generatedBufferReadMethods.TryGetValue(fullname, out var methodReference))
        {
            return methodReference;
        }
        
        foreach (var methodDefinition in bufferReaderExtendMethods)
        {
            var parameter = (ByReferenceType)methodDefinition.Parameters[2].ParameterType;
            if (parameter.ElementType.Resolve() == typeDefinition && parameter.IsArray == typeDefinition.IsArray)
            {
                methodReference = moduleDefinition.ImportReference(methodDefinition);
                break;
            }
        }

        if (methodReference == null)
        {
            if (typeReference.IsArray)
            {
                var type = typeReference.GetElementType();
                if (type.IsByte())
                {
                    methodReference = bufferReader_ReadByteArray_MethodReference;
                }

                if (type.IsStruct())
                {
                    var genericInstanceMethod = new GenericInstanceMethod(bufferReader_ReadUnmanagedArray_MethodReference);
                    var genericInstanceType = (GenericInstanceType)typeReference;
                    genericInstanceMethod.GenericArguments.Add(genericInstanceType.GenericArguments[0]);
                
                    methodReference = genericInstanceMethod;
                }
            }
            else
            {
                if (typeReference.IsByte())
                {
                    methodReference = bufferReader_ReadByte_MethodReference;
                }

                if (typeReference.IsString())
                {
                    methodReference = bufferReader_ReadString_MethodReference;
                }

                if (typeReference.Is(arraySegment_TypeReference))
                {
                    var genericInstanceMethod = new GenericInstanceMethod(bufferReader_ReadArraySegment_MethodReference);
                    var genericInstanceType = (GenericInstanceType)typeReference;
                    genericInstanceMethod.GenericArguments.Add(genericInstanceType.GenericArguments[0]);
                
                    methodReference = genericInstanceMethod;
                }
                else if (typeReference.IsValueType)
                {
                    var genericInstanceMethod = new GenericInstanceMethod(bufferReader_ReadUnmanaged_MethodReference);
                    genericInstanceMethod.GenericArguments.Add(typeReference);

                    methodReference = genericInstanceMethod;
                }
            }
        }

        if (methodReference != null)
        {
            generatedBufferReadMethods.Add(fullname, methodReference);
        }
        
        return methodReference;
    }
    
    private void ProcessNetworkBehaviours()
    {
        var behaviours = moduleDefinition.GetAllTypes().Where(typeDefinition => typeDefinition.Is(networkBehaivour_TypeReference));
        foreach (var behaviour in behaviours)
        {
            ProcessNetworkBehaviour(behaviour);
        }
    }

    private void ProcessNetworkBehaviour(TypeDefinition typeDefinition)
    {
        ProcessNetworkBehaviourHash(typeDefinition);
        ProcessNetworkBehaviourRpcs(typeDefinition);
        ProcessNetworkBehaviourVariables(typeDefinition);
        if (!typeDefinition.HasGenericParameters && !typeDefinition.IsGenericInstance)
        {
            CollectAllNetworkVariableFieldAndResolveGeneric(typeDefinition);
        }
    }

    private void ProcessNetworkBehaviourHash(TypeDefinition typeDefinition)
    {
        var methodDefinition = typeDefinition.Methods.FirstOrDefault(methodDefinition => methodDefinition.Name == NetworkBehaivour_GetHash_Name);
        if (methodDefinition != null)
        {
            return;
        }
        
        methodDefinition = new MethodDefinition(NetworkBehaivour_GetHash_Name, MethodAttributes.Assembly | MethodAttributes.Virtual | MethodAttributes.HideBySig, networkBehaviour_GetHash_MethodDefinition.ReturnType);
        typeDefinition.Methods.Add(methodDefinition);

        var ilProcessor = methodDefinition.Body.GetILProcessor();
        ilProcessor.Clear();
        
        var hash = GetReferenceHash(typeDefinition);
        if (hash == 0)
        {
            log.Error("hash is 0!", typeDefinition);
        }
        
        ilProcessor.Emit(OpCodes.Ldc_I4, unchecked((int)hash));
        ilProcessor.Emit(OpCodes.Ret);
    }

    private MethodDefinition ProcessNetworkBehaviourRpcs(TypeDefinition typeDefinition)
    {
        var methodDefinition = typeDefinition.Methods.FirstOrDefault(methodDefinition => methodDefinition.Name == NetworkBehaivour_InitializeRpcs_Name);
        if (methodDefinition != null)
        {
            return methodDefinition;
        }

        var rpcHandlers = new List<RpcHandler>();
        foreach (var md in typeDefinition.Methods)
        {
            var rpcAttribute = GetAndCheckRpcAttribute(md);
            if (rpcAttribute == null)
            {
                continue;
            }
            
            var methodId = GetReferenceHash(md);
            if (methodId == 0)
            {
                continue;
            }
            
            var handler = GenerateRpcHandler(md, rpcAttribute, methodId);
            if (handler == null)
            {
                continue;
            }
            
            var rpcHandler = new RpcHandler();
            rpcHandler.methodId = methodId;
            rpcHandler.methodDefinition = handler;
            
            rpcHandlers.Add(rpcHandler);

            InjectAndBlockRpcMethod(md, rpcAttribute, methodId);
        }
        
        methodDefinition = new MethodDefinition(NetworkBehaivour_InitializeRpcs_Name, MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.Void);
        typeDefinition.Methods.Add(methodDefinition);

        var ilProcessor = methodDefinition.Body.GetILProcessor();
        ilProcessor.Clear();
        
        foreach (var rpcHandler in rpcHandlers)
        {
            var md = rpcHandler.methodDefinition;
            typeDefinition.Methods.Add(md);

            //RpcMessageHelpers.RegisterRpcReceiveHandler(this, 1, __RpcHandler_Add1);
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldc_I4, unchecked((int)rpcHandler.methodId));
            ilProcessor.Emit(OpCodes.Ldnull);
            ilProcessor.Emit(OpCodes.Ldftn, md);
            ilProcessor.Emit(OpCodes.Newobj, rpcMessageHelpers_RpcReceiveHandlerDelegateCtor_MethodReference);
            ilProcessor.Emit(OpCodes.Call, rpcMessageHelpers_RegisterRpcReceiveHandler_MethodReference);
        }
        
        var baseTypeReference = typeDefinition.BaseType;
        if (baseTypeReference.Is(networkBehaivour_TypeReference))
        {
            var baseTypeDefinition = baseTypeReference.Resolve();
            var parentMethodDefinition = ProcessNetworkBehaviourRpcs(baseTypeDefinition);
            if (parentMethodDefinition != null)
            {
                var methodReference = moduleDefinition.ImportReference(parentMethodDefinition);
                if (baseTypeDefinition.HasGenericParameters)
                {
                    var instance = (GenericInstanceType)baseTypeReference;
                    methodReference = methodReference.MakeGenericMethod(instance.GenericArguments.ToArray());
                }
                
                ilProcessor.Emit(OpCodes.Nop);
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Call, methodReference);
                ilProcessor.Emit(OpCodes.Nop);
            }
        }

        ilProcessor.Emit(OpCodes.Ret);
        return methodDefinition;
    }

    private CustomAttribute GetAndCheckRpcAttribute(MethodDefinition methodDefinition)
    {
        CustomAttribute attribute = null;

        var voidDefinition = moduleDefinition.TypeSystem.Void.Resolve();
        foreach (var customAttribute in methodDefinition.CustomAttributes)
        {
            var attributeType = customAttribute.AttributeType;
            var isRpcAttribute = attributeType.Is(clientRpcAttribute_TypeRefrence) || attributeType.Is(serverRpcAttribute_TypeRefrence);
            if (isRpcAttribute)
            {
                var isValid = true;
                if (methodDefinition.IsStatic)
                {
                    log.Error("Rpc method must not be static!", methodDefinition);
                    isValid = false;
                }

                if (methodDefinition.IsAbstract)
                {
                    log.Error("Rpc method must not be abstract!", methodDefinition);
                    isValid = false;
                }

                if (methodDefinition.HasGenericParameters)
                {
                    log.Error("Rpc method must not be generic!", methodDefinition);
                    isValid = false;
                }

                if (methodDefinition.ReturnType.Resolve() != voidDefinition)
                {
                    log.Error("Rpc method must return `void`!", methodDefinition);
                    isValid = false;
                }

                if (methodDefinition.HasParameters && methodDefinition.Parameters.Any(parameter => parameter.ParameterType.IsByReference))
                {
                    log.Error("Rpc method must not have ref/out parameters!", methodDefinition);
                    isValid = false;
                }

                if (isValid)
                {
                    attribute = customAttribute;
                }
                
                break;
            }
        }
        
        foreach (var customAttribute in methodDefinition.CustomAttributes)
        {
            if (customAttribute.AttributeType.Name == nameof(AsyncStateMachineAttribute))
            {
                log.Error("Rpc method cannot be 'async'", methodDefinition);
                attribute = null;
                break;
            }
        }

        return attribute;
    }

    private MethodDefinition GenerateRpcHandler(MethodDefinition methodDefinition, CustomAttribute attribute, uint methodId)
    {
        var handler = new MethodDefinition(string.Format("__RpcHandler_{0}", methodId), MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.Void);
        handler.Parameters.Add(new ParameterDefinition("target", ParameterAttributes.None, networkBehaivour_TypeReference));
        handler.Parameters.Add(new ParameterDefinition("reader", ParameterAttributes.None, bufferReader_TypeReference));
        handler.Parameters.Add(new ParameterDefinition("connection", ParameterAttributes.None, networkConnection_TypeReference));

        var body = handler.Body;
        
        var networkManagerLocIndex = body.Variables.Count;
        body.Variables.Add(new VariableDefinition(networkManager_TypeReference));

        var parametersLocIndex = networkManagerLocIndex + 1;
        var parameterCount = methodDefinition.Parameters.Count;
        for (var i = 0; i < parameterCount; i++)
        {
            body.Variables.Add(new VariableDefinition(methodDefinition.Parameters[i].ParameterType));
        }

        var ilProcessor = body.GetILProcessor();
        ilProcessor.Clear();

        var returnInstruction = ilProcessor.Create(OpCodes.Ret);
        
        //var networkManager = target.NetworkManager;
        ilProcessor.Emit(OpCodes.Ldarg_0);
        ilProcessor.Emit(OpCodes.Callvirt, networkBehaviour_GetNetworkManager_MethodReference);
        ilProcessor.Emit(OpCodes.Stloc, networkManagerLocIndex);
        
        //if (networkManger == null || !networkManager.isListening) return
        ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
        ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);
        ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
        ilProcessor.Emit(OpCodes.Callvirt, networkManager_GetIsListening_MethodReference);
        ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);

        var trueInstruction = ilProcessor.Create(OpCodes.Nop);
        if (attribute.AttributeType.Is(serverRpcAttribute_TypeRefrence) && attribute.TryGetField(nameof(ServerRpcAttribute.requireOwnership), out bool requireOwnership) && requireOwnership)
        {
            // if (target.NetworkObject.ownerConnection != connection) return
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldfld, networkBehaviour_NetworkObject_FieldReference);
            ilProcessor.Emit(OpCodes.Callvirt, networkObject_GetOwnerConnection_MethodReference);
            ilProcessor.Emit(OpCodes.Ldarg_2);
            ilProcessor.Emit(OpCodes.Ceq);
            ilProcessor.Emit(OpCodes.Brtrue, trueInstruction);
            
            ilProcessor.Emit(OpCodes.Ldstr, $"Only the owner can invoke a ServerRpc that requires ownership! {methodDefinition.FullName}");
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Callvirt, debug_LogError2_MethodReference);
            ilProcessor.Emit(OpCodes.Br_S, returnInstruction);
        }
        
        // NetworkBehaviour.rpcStage = 1
        ilProcessor.Append(trueInstruction);
        ilProcessor.Emit(OpCodes.Ldarg_0);
        ilProcessor.Emit(OpCodes.Ldc_I4_1);
        ilProcessor.Emit(OpCodes.Stfld, networkBehaivour_rpcStage_FieldReference);
        
        // NetworkBehaviour.rpcContext.sendConnection = connection
        ilProcessor.Emit(OpCodes.Ldarg_0);
        ilProcessor.Emit(OpCodes.Ldflda, networkBehaviour_RpcContext_FieldReference);
        ilProcessor.Emit(OpCodes.Ldarg_2);
        ilProcessor.Emit(OpCodes.Stfld, networkBehaviour_RpcContext_SendConnection_FieldReference);
        
        // NetworkBehaviour.XXXRpc()
        var declaringType = methodDefinition.DeclaringType;
        
        var castType = moduleDefinition.ImportReference(declaringType);
        var callMethod = moduleDefinition.ImportReference(methodDefinition);
        if (declaringType.HasGenericParameters)
        {
            var count = declaringType.GenericParameters.Count;
            var types = new TypeReference[count];
            for (var i = 0; i < count; i++)
            {
                types[i] = declaringType.GenericParameters[i];
            }
        
            castType = castType.MakeGenericInstanceType(types);
            callMethod = callMethod.MakeGenericMethod(types);
        }

        for (var i = 0; i < parameterCount; i++)
        {
            var parameterType = methodDefinition.Parameters[i].ParameterType;
            var readMethod = GetBufferReadMethod(parameterType);
            if (readMethod == null)
            {
                log.Error("read method is null", parameterType);
                continue;
            }

            switch (readMethod.Parameters.Count)
            {
                case 1:
                    ilProcessor.Emit(OpCodes.Ldarga, 1);
                    break;
                case 3:
                    ilProcessor.Emit(OpCodes.Ldarg_1);
                    ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
                    break;
            }

            ilProcessor.Emit(OpCodes.Ldloca, parametersLocIndex + i);
            ilProcessor.Emit(OpCodes.Call, readMethod);
        }
        
        ilProcessor.Emit(OpCodes.Ldarg_0);
        ilProcessor.Emit(OpCodes.Castclass, castType);
        for (var i = 0; i < parameterCount; i++)
        {
            ilProcessor.Emit(OpCodes.Ldloc, parametersLocIndex + i);
        }
        
        ilProcessor.Emit(OpCodes.Callvirt, callMethod);
        
        // NetworkBehaviour.rpcStage = 0
        ilProcessor.Emit(OpCodes.Ldarg_0);
        ilProcessor.Emit(OpCodes.Ldc_I4_0);
        ilProcessor.Emit(OpCodes.Stfld, networkBehaivour_rpcStage_FieldReference);
        
        // NetworkBehaviour.rpcContext.Clear()
        ilProcessor.Emit(OpCodes.Ldarg_0);
        ilProcessor.Emit(OpCodes.Ldflda, networkBehaviour_RpcContext_FieldReference);
        ilProcessor.Emit(OpCodes.Callvirt, networkBehaviour_RpcContext_Clear_MethodReference);
        
        ilProcessor.Append(returnInstruction);
        return handler;
    }

    private void InjectAndBlockRpcMethod(MethodDefinition methodDefinition, CustomAttribute attribute, uint methodId)
    {
        var isServerRpc = attribute.AttributeType.Is(serverRpcAttribute_TypeRefrence);

        var body = methodDefinition.Body;
        var networkManagerLocIndex = body.Variables.Count;
        body.Variables.Add(new VariableDefinition(networkManager_TypeReference));

        var bufferWriterLockIndex = networkManagerLocIndex + 1;
        body.Variables.Add(new VariableDefinition(bufferWriter_TypeReference));

        var ilProcessor = body.GetILProcessor();

        var oriInstructions = new Collection<Instruction>(body.Instructions);
        oriInstructions.RemoveAt(oriInstructions.Count - 1);
        
        ilProcessor.Clear();
        var returnInstruction = ilProcessor.Create(OpCodes.Ret);

        //var networkManager = target.NetworkManager;
        ilProcessor.Emit(OpCodes.Ldarg_0);
        ilProcessor.Emit(OpCodes.Callvirt, networkBehaviour_GetNetworkManager_MethodReference);
        ilProcessor.Emit(OpCodes.Stloc, networkManagerLocIndex);

        //if (networkManger == null || !networkManager.isListening) return
        ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
        ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);
        ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
        ilProcessor.Emit(OpCodes.Callvirt, networkManager_GetIsListening_MethodReference);
        ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);

        var falseInstruction = ilProcessor.Create(OpCodes.Nop);
        //if (rpcStage == 0)
        ilProcessor.Emit(OpCodes.Ldarg_0);
        ilProcessor.Emit(OpCodes.Ldfld, networkBehaivour_rpcStage_FieldReference);
        ilProcessor.Emit(OpCodes.Brtrue, falseInstruction);
        ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
        if (isServerRpc)
        {
            //if (networkManager.isClient)
            ilProcessor.Emit(OpCodes.Callvirt, networkManager_GetIsClient_MethodReference);
            ilProcessor.Emit(OpCodes.Brfalse, falseInstruction);
            
            var requireOwnershipInstruction = ilProcessor.Create(OpCodes.Nop);
            
            var requireOwnership = attribute.GetField(nameof(ServerRpcAttribute.requireOwnership), false);
            if (requireOwnership)
            {
                //if (!networkObject.isOwned) {
                //    Debug.LogError($"Only the owner can invoke a ClientRpc that requires ownership! {methodDefinition.FullName}");
                //    return
                //}
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Ldfld, networkBehaviour_NetworkObject_FieldReference);
                ilProcessor.Emit(OpCodes.Call, networkObject_GetIsOwned_MethodReference);
                ilProcessor.Emit(OpCodes.Brtrue, requireOwnershipInstruction);

                ilProcessor.Emit(OpCodes.Ldstr, $"Only the owner can invoke a ClientRpc that requires ownership! {methodDefinition.FullName}");
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Callvirt, debug_LogError2_MethodReference);
                ilProcessor.Emit(OpCodes.Br, returnInstruction);
            }
            
            ilProcessor.Append(requireOwnershipInstruction);

            //NetworkBehaviour.StartServerRpc()
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Call, networkBehaviour_StartServerRpc_MethodReference);
            ilProcessor.Emit(OpCodes.Stloc, bufferWriterLockIndex);

            //BufferWriter.Write()
            var parameterCount = methodDefinition.Parameters.Count;
            for (var i = 0; i < parameterCount; i++)
            {
                var parameterType = methodDefinition.Parameters[i].ParameterType;
                var writeMethod = GetBufferWriteMethod(parameterType);
                if (writeMethod == null)
                {
                    log.Error("read method is null", parameterType);
                    continue;
                }

                switch (writeMethod.Parameters.Count)
                {
                    case 1:
                        ilProcessor.Emit(OpCodes.Ldloca, bufferWriterLockIndex);
                        if (writeMethod.Parameters[0].ParameterType.IsByReference)
                        {
                            ilProcessor.Emit(OpCodes.Ldarga, i + 1);
                        }
                        else
                        {
                            ilProcessor.Emit(OpCodes.Ldarg, i + 1);
                        }
                        break;
                    case 3:
                        ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
                        if (writeMethod.Parameters[2].ParameterType.IsByReference)
                        {
                            ilProcessor.Emit(OpCodes.Ldarga, i + 1);
                        }
                        else
                        {
                            ilProcessor.Emit(OpCodes.Ldarg, i + 1);
                        }
                        break;
                }

                ilProcessor.Emit(OpCodes.Call, writeMethod);
            }
            
            //NetworkBehaviour.EndServerRpc()
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldloca, bufferWriterLockIndex);
            ilProcessor.Emit(OpCodes.Ldc_I4, unchecked((int)methodId));
            ilProcessor.Emit(OpCodes.Call, networkBehaviour_EndServerRpc_MethodReference);
        }
        else
        {
            //if (networkManager.isServer)
            ilProcessor.Emit(OpCodes.Callvirt, networkManager_GetIsServer_MethodReference);
            ilProcessor.Emit(OpCodes.Brfalse, falseInstruction);
            
            //NetworkBehaviour.StartClientRpc()
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Call, networkBehaviour_StartClientRpc_MethodReference);
            ilProcessor.Emit(OpCodes.Stloc, bufferWriterLockIndex);
            
            //BufferWriter.Write();
            var parameterCount = methodDefinition.Parameters.Count;
            for (var i = 0; i < parameterCount; i++)
            {
                var parameterType = methodDefinition.Parameters[i].ParameterType;
                var writeMethod = GetBufferWriteMethod(parameterType);
                if (writeMethod == null)
                {
                    log.Error("read method is null", parameterType);
                    continue;
                }

                switch (writeMethod.Parameters.Count)
                {
                    case 1:
                        ilProcessor.Emit(OpCodes.Ldloca, bufferWriterLockIndex);
                        if (writeMethod.Parameters[0].ParameterType.IsByReference)
                        {
                            ilProcessor.Emit(OpCodes.Ldarga, i + 1);
                        }
                        else
                        {
                            ilProcessor.Emit(OpCodes.Ldarg, i + 1);
                        }
                        break;
                    case 3:
                        ilProcessor.Emit(OpCodes.Ldloc, bufferWriterLockIndex);
                        ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
                        if (writeMethod.Parameters[2].ParameterType.IsByReference)
                        {
                            ilProcessor.Emit(OpCodes.Ldarga, i + 1);
                        }
                        else
                        {
                            ilProcessor.Emit(OpCodes.Ldarg, i + 1);
                        }
                        break;
                }

                ilProcessor.Emit(OpCodes.Call, writeMethod);
            }
            
            //NetworkBehaviour.EndClientRpc()
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldloca, bufferWriterLockIndex);
            ilProcessor.Emit(OpCodes.Ldc_I4, unchecked((int)methodId));

            var sendToLocal = attribute.GetField(nameof(ClientRpcAttribute.sendToLocal), true);
            ilProcessor.Emit(sendToLocal ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
            ilProcessor.Emit(OpCodes.Call, networkBehaviour_EndClientRpc_MethodReference);
        }
        
        ilProcessor.Append(falseInstruction);
        
        //if (this.rpcStage == 0) return;
        ilProcessor.Emit(OpCodes.Ldarg_0);
        ilProcessor.Emit(OpCodes.Ldfld, networkBehaivour_rpcStage_FieldReference);
        ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);
        if (isServerRpc)
        {
            //if (!this.networkManager.isServer) return
            ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
            ilProcessor.Emit(OpCodes.Call, networkManager_GetIsServer_MethodReference);
            ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);
        }
        else
        {
            //if (!this.networkManager.isClient) return
            ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
            ilProcessor.Emit(OpCodes.Call, networkManager_GetIsClient_MethodReference);
            ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);
        }

        ilProcessor.Emit(OpCodes.Ldarg_0);
        ilProcessor.Emit(OpCodes.Ldc_I4_0);
        ilProcessor.Emit(OpCodes.Stfld, networkBehaivour_rpcStage_FieldReference);
        foreach (var instruction in oriInstructions)
        {
            ilProcessor.Append(instruction);
        }
        
        ilProcessor.Append(returnInstruction);
    }
    
    private MethodDefinition ProcessNetworkBehaviourVariables(TypeDefinition typeDefinition)
    {
        var methodDefinition = typeDefinition.Methods.FirstOrDefault(methodDefinition => methodDefinition.Name == NetworkBehaivour_InitializeVariables_Name);
        if (methodDefinition != null)
        {
            return methodDefinition;
        }
        
        methodDefinition = new MethodDefinition(NetworkBehaivour_InitializeVariables_Name, MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.Void);
        methodDefinition.Body.Variables.Add(new VariableDefinition(moduleDefinition.TypeSystem.Boolean));
        typeDefinition.Methods.Add(methodDefinition);

        var ilProcessor = methodDefinition.Body.GetILProcessor();
        ilProcessor.Emit(OpCodes.Nop);

        foreach (var fieldDefinition in typeDefinition.Fields)
        {
            var fieldType = fieldDefinition.FieldType;
            if (!fieldType.Is(networkVariableBase_TypeReference))
            {
                continue;
            }

            var fieldReference = moduleDefinition.ImportReference(fieldDefinition);
            if (typeDefinition.HasGenericParameters)
            {
                var genericInstanceType = new GenericInstanceType(fieldDefinition.DeclaringType);
                foreach (var parameter in fieldDefinition.DeclaringType.GenericParameters)
                {
                    genericInstanceType.GenericArguments.Add(parameter);
                }
                
                fieldReference = new FieldReference(fieldDefinition.Name, fieldType, genericInstanceType);
            }

            // if({variable} == null){
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldfld, fieldReference);
            ilProcessor.Emit(OpCodes.Ldnull);
            ilProcessor.Emit(OpCodes.Ceq);
            ilProcessor.Emit(OpCodes.Stloc_0);
            ilProcessor.Emit(OpCodes.Ldloc_0);
            
            var falseInstruction = ilProcessor.Create(OpCodes.Nop);
            ilProcessor.Emit(OpCodes.Brfalse_S, falseInstruction);
            
            //Debug.LogError()
            ilProcessor.Emit(OpCodes.Nop);
            ilProcessor.Emit(OpCodes.Ldstr, $"Field {fieldDefinition.FullName} is null!");
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Call, debug_LogError2_MethodReference);
            
            // }

            var trueInstruction = ilProcessor.Create(OpCodes.Nop);
            ilProcessor.Emit(OpCodes.Br_S, trueInstruction);
            ilProcessor.Append(falseInstruction);
            
            // {variable}.Initialize(this);
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldfld, fieldReference);
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Callvirt, networkVariableBase_Initialize_MethodReference);
            ilProcessor.Emit(OpCodes.Nop);
            
            // NetworkVariableFields.Add({variable});
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldfld, networkBehaivour_networkVariables_FieldReference);
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldfld, fieldReference);
            ilProcessor.Emit(OpCodes.Callvirt, list_NetworkVariableBase_Add_MethodReference);
            ilProcessor.Append(trueInstruction);
        }

        var baseTypeReference = typeDefinition.BaseType;
        if (baseTypeReference.Is(networkBehaivour_TypeReference))
        {
            var baseTypeDefinition = baseTypeReference.Resolve();
            var parentMethodDefinition = ProcessNetworkBehaviourVariables(baseTypeDefinition);
            if (parentMethodDefinition != null)
            {
                var methodReference = moduleDefinition.ImportReference(parentMethodDefinition);
                if (baseTypeDefinition.HasGenericParameters)
                {
                    var instance = (GenericInstanceType)baseTypeReference;
                    methodReference = methodReference.MakeGenericMethod(instance.GenericArguments.ToArray());
                }
                
                ilProcessor.Emit(OpCodes.Nop);
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Call, methodReference);
                ilProcessor.Emit(OpCodes.Nop);
            }
        }

        ilProcessor.Emit(OpCodes.Ret);
        return methodDefinition;
    }

    private void CollectAllNetworkVariableFieldAndResolveGeneric(TypeReference typeReference)
    {
        var dic = new Dictionary<string, TypeReference>();

        while (typeReference != null && typeReference.Name != nameof(NetworkBehaviour))
        {
            var typeDefinition = typeReference.Resolve();

            dic.Clear();
            if (typeReference.IsGenericInstance)
            {
                var genericInstanceType = (GenericInstanceType)typeReference;
                for (var i = 0; i < typeDefinition.GenericParameters.Count; i++)
                {
                    dic.Add(typeDefinition.GenericParameters[i].Name, genericInstanceType.GenericArguments[i]);
                }
            }

            foreach (var fieldDefinition in typeDefinition.Fields)
            {
                var fieldType = fieldDefinition.FieldType;
                var type = fieldType.Cast(networkVariable_TypeReference);
                if (type == null)
                {
                    continue;
                }

                if (!type.IsGenericInstance)
                {
                    continue;
                }

                var g = (GenericInstanceType)type;
                if (g.GenericArguments.Count != 1)
                {
                    continue;
                }
                
                var argument = g.GenericArguments[0];
                if (!argument.IsGenericParameter)
                {
                    AddNetworkVariableArgumentType(argument);
                }
                else if (dic.TryGetValue(argument.FullName, out var t))
                {
                    AddNetworkVariableArgumentType(t);
                }
            }

            typeReference = typeDefinition.BaseType;
        }
    }

    private void AddNetworkVariableArgumentType(TypeReference typeReference)
    {
        if (typeReference.IsStruct())
        {
            networkVariableArgumentTypes.Add(typeReference);
        }
    }

    private void ProcessNetworkMessageSerializations()
    {
        var networkVariableSerializers = new HashSet<NetworkVariableSerializer>();
        CollectNetworkMessageSerializations(networkVariableSerializers);

        if (networkVariableArgumentTypes.Count == 0 && networkVariableSerializers.Count == 0)
        {
            return;
        }

        var initialize_TypeDefinition = new TypeDefinition("__ILPost_Generate", "Initialize", TypeAttributes.AnsiClass | TypeAttributes.NotPublic | TypeAttributes.Sealed | TypeAttributes.Abstract | TypeAttributes.BeforeFieldInit, moduleDefinition.TypeSystem.Object);

        var serializations_MethodDefinition = new MethodDefinition("Serializations", MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.Void);
        serializations_MethodDefinition.AddRuntimeInitializeOnLoadAttribute(assemblyDefinition);
        serializations_MethodDefinition.AddInitializeOnLoadAttribute(assemblyDefinition);
        serializations_MethodDefinition.AddModuleInitializeAttribute(assemblyDefinition);

        var ilProcessor = serializations_MethodDefinition.Body.GetILProcessor();
        ilProcessor.Emit(OpCodes.Nop);

        var fieldType = new GenericInstanceType(inetworkVariableSerializer_TypeReference);
        foreach (var parameter in inetworkVariableSerializer_TypeReference.GenericParameters)
        {
            fieldType.GenericArguments.Add(parameter);
        }
        
        foreach (var networkVariableSerializer in networkVariableSerializers)
        {
            ilProcessor.Emit(OpCodes.Newobj, networkVariableSerializer.methodReference);
            
            var fieldReference = new FieldReference("serializer", fieldType, networkVariableSerialization_TypeReference.MakeGenericInstanceType(networkVariableSerializer.argument));
            ilProcessor.Emit(OpCodes.Stsfld, fieldReference);
        }

        foreach (var typeReference in networkVariableArgumentTypes)
        {
            var methodReference = unmanagedNetworkVariableSerializer_Ctor_MethodReference.MakeGenericMethod(typeReference);
            ilProcessor.Emit(OpCodes.Newobj, methodReference);
            
            var fieldReference = new FieldReference("serializer", fieldType, networkVariableSerialization_TypeReference.MakeGenericInstanceType(typeReference));
            ilProcessor.Emit(OpCodes.Stsfld, fieldReference);
        }
        
        ilProcessor.Emit(OpCodes.Ret);
        
        initialize_TypeDefinition.Methods.Add(serializations_MethodDefinition);
        moduleDefinition.Types.Add(initialize_TypeDefinition);
    }
    
    private void CollectNetworkMessageSerializations(HashSet<NetworkVariableSerializer> networkVariableSerializers)
    {
        foreach (var typeDefinition in moduleDefinition.GetAllTypes())
        {
            if (!typeDefinition.IsClass || typeDefinition.IsInterface || typeDefinition.IsAbstract || typeDefinition.IsSealed || typeDefinition.HasGenericParameters)
            {
                continue;
            }

            var methodDefinition = typeDefinition.FindCtor();
            if (methodDefinition == null)
            {
                continue;
            }

            var methodReference = moduleDefinition.ImportReference(methodDefinition);
            if (methodReference == null)
            {
                continue;
            }

            var typeReference = typeDefinition.Cast(inetworkVariableSerializer_TypeReference);
            if (typeReference != null && typeReference.IsGenericInstance)
            {
                var genericInstanceType = (GenericInstanceType)typeReference;
                if (genericInstanceType.GenericArguments.Count == 1)
                {
                    networkVariableSerializers.Add(new NetworkVariableSerializer() { methodReference = methodReference, argument = genericInstanceType.GenericArguments[0]});
                }
            }
        }
    }

    private void ProcessAccess()
    {
        if (!isFrameworkNetcodeAssembly)
        {
            return;
        }
        
        networkBehaviour_InitializeVariables_MethodDefinition.IsFamily = true;
        networkBehaviour_InitializeRpcs_MethodDefinition.IsFamily = true;
        networkBehaivour_rpcStage_FieldReference.Resolve().IsFamily = true;
        networkBehaivour_networkVariables_FieldReference.Resolve().IsFamily = true;
        networkBehaviour_StartServerRpc_MethodReference.Resolve().IsFamily = true;
        networkBehaviour_EndServerRpc_MethodReference.Resolve().IsFamily = true;
        networkBehaviour_StartClientRpc_MethodReference.Resolve().IsFamily = true;
        networkBehaviour_EndClientRpc_MethodReference.Resolve().IsFamily = true;
        networkBehaviour_RpcContext_FieldReference.Resolve().IsFamily = true;
        networkBehaviour_RpcContext_TypeDefinition.IsNestedFamily = true;
    }

    private static uint GetReferenceHash(MemberReference reference)
    {
        var str = string.Format("{0}/{1}", reference.Module.Name, reference.FullName);
        return XXHash.ToUint32(Encoding.UTF8.GetBytes(str));
    }
    
    private struct NetworkVariableSerializer
    {
        public MethodReference methodReference;
        public TypeReference argument;
    }
    
    private struct RpcHandler
    {
        public string methodName;
        public MethodDefinition methodDefinition;
        public uint methodId;
    }
}
