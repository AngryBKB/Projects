using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Framework.CodeGen;
using Framework.Serialization;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
using Mono.Collections.Generic;
using Unity.CompilationPipeline.Common.ILPostProcessing;
using UnityEngine;
using ILogger = Framework.CodeGen.ILogger;

namespace Framework.Netcode.CodeGen
{
    public class NetcodeILPP : ILPostProcessor
    {
        private bool isFrameworkNetcodeAssembly;
        private bool isDefineEditor;
        private AssemblyDefinition assemblyDefinition;
        private ModuleDefinition moduleDefinition;
        private IAssemblyResolver assemblyResolver;
        private ModuleDefinition netcodeModuleDefinition;

        private readonly ILogger log = new ILPostProcessorLogger();

        private TypeReference networkManager_TypeReference;
        private MethodReference networkManager_GetInstance_MethodReference;
        private MethodReference networkManager_GetIsServer_MethodReference;
        private MethodReference networkManager_GetIsClient_MethodReference;
        private MethodReference networkManager_GetIsListening_MethodReference;

        private const string NetworkBehaviour_Name = nameof(NetworkBehaviour);
        private const string NetworkBehaivour_InitializeVariables_Name = nameof(NetworkBehaviour.InitializeVariables);
        private const string NetworkBehaivour_InitializeRpcs_Name = nameof(NetworkBehaviour.InitializeRpcs);
        private const string NetworkBehaivour_GetHash_Name = nameof(NetworkBehaviour.GetHash);
        private TypeReference networkBehaivour_TypeReference;
        private MethodDefinition networkBehaviour_InitializeVariables_MethodDefinition;
        private MethodDefinition networkBehaviour_InitializeRpcs_MethodDefinition;
        private MethodDefinition networkBehaviour_GetHash_MethodDefinition;
        private FieldReference networkBehaivour_NetworkVariables_FieldReference;
        private FieldReference networkBehaivour_RpcStage_FieldReference;
        private MethodReference networkBehaviour_GetNetworkManager_MethodReference;
        private MethodReference networkBehaviour_GetIsOwned_MethodReference;
        private MethodReference networkBehaviour_GetIsLocalPlayer_MethodReference;
        private FieldReference networkBehaviour_Owner_FieldReference;
        private FieldReference networkBehaviour_RpcContext_FieldReference;
        private MethodReference networkBehaviour_StartClientRpc_MethodReference;
        private MethodReference networkBehaviour_EndClientRpc_MethodReference;
        private MethodReference networkBehaviour_StartServerRpc_MethodReference;
        private MethodReference networkBehaviour_EndServerRpc_MethodReference;
        private MethodReference networkBehaviour_StartTargetRpc_MethodReference;
        private MethodReference networkBehaviour_EndTargetRpc_MethodReference;
        private TypeDefinition networkBehaviour_RpcContext_TypeDefinition;
        private FieldReference networkBehaviour_RpcContext_SendConnection_FieldReference;
        private MethodReference networkBehaviour_RpcContext_Clear_MethodReference;

        private TypeReference networkObject_TypeReference;
        private MethodReference networkObject_GetOwnerConnection_MethodReference;
        private MethodReference networkObject_GetIsOwned_MethodReference;

        private TypeReference networkConnection_TypeReference;

        private TypeReference clientRpcAttribute_TypeReference;
        private TypeReference serverRpcAttribute_TypeReference;
        private TypeReference targetRpcAttribute_TypeReference;
        private TypeDefinition serverClientAttribute_TypeDefinition;
        private TypeDefinition serverAttribute_TypeDefinition;
        private TypeDefinition clientAttribute_TypeDefinition;
        private TypeDefinition ownedAttribute_TypeDefinition;

        private TypeReference bufferWriter_TypeReference;
        private TypeReference bufferReader_TypeReference;

        private TypeDefinition rpcMessageHelpers_TypeDefinition;
        private MethodReference rpcMessageHelpers_RegisterRpcReceiveHandler_MethodReference;
        private MethodReference rpcMessageHelpers_RpcReceiveHandlerDelegateCtor_MethodReference;
        private MethodReference rpcMessageHelpers_IsRegistered_MethodReference;

        private TypeDefinition inetworkMessage_TypeDefinition;
        private MethodReference networkMessageHandlers_RegisterMessageHandlers_MethodReference;

        private TypeReference networkVariableBase_TypeReference;
        private MethodReference networkVariableBase_Initialize_MethodReference;

        private TypeReference networkVariable_TypeReference;
        private TypeReference inetworkVariableSerializer_TypeReference;
        private TypeDefinition networkVariableSerialization_TypeDefinition;
        private TypeReference networkVariableSerialization_TypeReference;
        private MethodReference unmanagedNetworkVariableSerializer_Ctor_MethodReference;

        private MethodReference list_NetworkVariableBase_Add_MethodReference;
        private MethodReference list_NetworkVariableBase_SetCapacity_MethodReference;
        private MethodReference debug_LogWarning1_MethodReference;
        private MethodReference debug_LogWarning2_MethodReference;
        private MethodReference debug_LogError1_MethodReference;
        private MethodReference debug_LogError2_MethodReference;

        private const string Framework_Netcode_Assembly_Name = "Framework.Netcode";
        private const string Framework_Netcode_Module_Name = "Framework.Netcode.dll";

        private MethodReference bufferWriter_WriteByte_MethodReference;
        private MethodReference bufferWriter_WriteUnmanaged_MethodReference;
        private MethodReference bufferWriter_WriteUnmanagedArray_MethodReference;

        private MethodReference bufferWriter_WriteArraySegment_MethodReference;

        // private MethodReference bufferWriter_WriteNativeArray_MethodReference;
        private MethodReference bufferWriter_WriteString_MethodReference;
        private MethodReference bufferWriter_WriteByteArray_MethodReference;

        private MethodReference bufferReader_ReadByte_MethodReference;
        private MethodReference bufferReader_ReadUnmanaged_MethodReference;
        private MethodReference bufferReader_ReadUnmanagedArray_MethodReference;

        private MethodReference bufferReader_ReadArraySegment_MethodReference;

        // private MethodReference bufferReader_ReadNativeArray_MethodReference;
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
            isDefineEditor = compiledAssembly.Defines.Any(define => define == "UNITY_EDITOR");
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
                    ProcessAttributes();
                    ProcessInitializes();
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
                            case nameof(NetworkManager.Instance):
                                networkManager_GetInstance_MethodReference = moduleDefinition.ImportReference(propertyDefinition.GetMethod);
                                break;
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
                else if (networkBehaivour_TypeReference == null && name == NetworkBehaviour_Name)
                {
                    networkBehaivour_TypeReference = moduleDefinition.ImportReference(typeDefinition);

                    foreach (var methodDefinition in typeDefinition.Methods)
                    {
                        switch (methodDefinition.Name)
                        {
                            case NetworkBehaivour_InitializeVariables_Name:
                                networkBehaviour_InitializeVariables_MethodDefinition = methodDefinition;
                                break;
                            case NetworkBehaivour_InitializeRpcs_Name:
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
                            case nameof(NetworkBehaviour.StartTargetRpc):
                                networkBehaviour_StartTargetRpc_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                                break;
                            case nameof(NetworkBehaviour.EndTargetRpc):
                                networkBehaviour_EndTargetRpc_MethodReference = moduleDefinition.ImportReference(methodDefinition);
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
                                networkBehaivour_NetworkVariables_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                                break;
                            case nameof(NetworkBehaviour.rpcStage):
                                networkBehaivour_RpcStage_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                                break;
                            case nameof(NetworkBehaviour.owner):
                                networkBehaviour_Owner_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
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
                            case nameof(NetworkBehaviour.isOwned):
                                networkBehaviour_GetIsOwned_MethodReference = moduleDefinition.ImportReference(propertyDefinition.GetMethod);
                                break;
                            case nameof(NetworkBehaviour.isLocalPlayer):
                                networkBehaviour_GetIsLocalPlayer_MethodReference = moduleDefinition.ImportReference(propertyDefinition.GetMethod);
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
                else if (clientRpcAttribute_TypeReference == null && name == nameof(ClientRpcAttribute))
                {
                    clientRpcAttribute_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                }
                else if (serverRpcAttribute_TypeReference == null && name == nameof(ServerRpcAttribute))
                {
                    serverRpcAttribute_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                }
                else if (targetRpcAttribute_TypeReference == null && name == nameof(TargetRpcAttribute))
                {
                    targetRpcAttribute_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                }
                else if (serverClientAttribute_TypeDefinition == null && name == nameof(ServerClientAttribute))
                {
                    serverClientAttribute_TypeDefinition = typeDefinition;
                }
                else if (serverAttribute_TypeDefinition == null && name == nameof(ServerAttribute))
                {
                    serverAttribute_TypeDefinition = typeDefinition;
                }
                else if (clientAttribute_TypeDefinition == null && name == nameof(ClientAttribute))
                {
                    clientAttribute_TypeDefinition = typeDefinition;
                }
                else if (ownedAttribute_TypeDefinition == null && name == nameof(OwnedAttribute))
                {
                    ownedAttribute_TypeDefinition = typeDefinition;
                }
                else if (networkConnection_TypeReference == null && name == nameof(NetworkConnection))
                {
                    networkConnection_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                }
                else if (rpcMessageHelpers_TypeDefinition == null && name == nameof(RpcMessageHelpers))
                {
                    rpcMessageHelpers_TypeDefinition = typeDefinition;
                    foreach (var methodDefinition in typeDefinition.Methods)
                    {
                        switch (methodDefinition.Name)
                        {
                            case nameof(RpcMessageHelpers.RegisterRpcReceiveHandler):
                                rpcMessageHelpers_RegisterRpcReceiveHandler_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                                break;
                            case nameof(RpcMessageHelpers.IsRegistered):
                                rpcMessageHelpers_IsRegistered_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                                break;
                        }
                    }
                }
                else if (rpcMessageHelpers_RpcReceiveHandlerDelegateCtor_MethodReference == null && name == nameof(RpcMessageHelpers.RpcReceiveHandler))
                {
                    rpcMessageHelpers_RpcReceiveHandlerDelegateCtor_MethodReference = moduleDefinition.ImportReference(typeDefinition.FindCtor());
                }
                else if (networkMessageHandlers_RegisterMessageHandlers_MethodReference == null && name == nameof(NetworkMessageHandlers))
                {
                    foreach (var methodDefinition in typeDefinition.Methods)
                    {
                        switch (methodDefinition.Name)
                        {
                            case nameof(NetworkMessageHandlers.RegisterMessageHandler):
                                networkMessageHandlers_RegisterMessageHandlers_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                                break;
                        }
                    }
                }
                else if (inetworkMessage_TypeDefinition == null && name == nameof(INetworkMessage))
                {
                    inetworkMessage_TypeDefinition = typeDefinition;
                }
            }

            bufferWriter_TypeReference = moduleDefinition.ImportReference(typeof(BufferWriter));
            bufferReader_TypeReference = moduleDefinition.ImportReference(typeof(BufferReader));

            var type = typeof(List<NetworkVariableBase>);
            list_NetworkVariableBase_Add_MethodReference = moduleDefinition.ImportReference(type.GetMethod("Add"));
            list_NetworkVariableBase_SetCapacity_MethodReference = moduleDefinition.ImportReference(type.GetMethod("set_Capacity"));

            type = typeof(Debug);

            var args = new Type[] { typeof(object) };
            debug_LogWarning1_MethodReference = moduleDefinition.ImportReference(type.GetMethod("LogWarning", args));
            debug_LogError1_MethodReference = moduleDefinition.ImportReference(type.GetMethod("LogError", args));

            args = new Type[] { typeof(object), typeof(UnityEngine.Object) };
            debug_LogError2_MethodReference = moduleDefinition.ImportReference(type.GetMethod("LogError", args));
            debug_LogWarning2_MethodReference = moduleDefinition.ImportReference(type.GetMethod("LogWarning", args));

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
                // log.Warning(parameter.ParameterType.FullName);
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

                // log.Warning(parameter.ParameterType.FullName);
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
                if (assembly != null && assembly.MainModule.AssemblyReferences.Any(name => name.Name == Framework_Netcode_Assembly_Name))
                {
                    assemblies.Add(assembly);
                }
            }

            if (assemblies.Count == 0)
            {
                return;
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
                                if (methodDefinition.HasGenericParameters)
                                {
                                    bufferWriterExtendMethods.Add(methodDefinition);
                                }
                                else
                                {
                                    bufferWriterExtendMethods.Insert(0, methodDefinition);
                                }
                            }
                            else if (buffer.Is(bufferReader_TypeReference) && parameters[2].ParameterType.IsByReference)
                            {
                                if (methodDefinition.HasGenericParameters)
                                {
                                    bufferReaderExtendMethods.Add(methodDefinition);
                                }
                                else
                                {
                                    bufferReaderExtendMethods.Insert(0, methodDefinition);
                                }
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

                if (parameterType.IsArray == typeDefinition.IsArray)
                {
                    if (methodDefinition.HasGenericParameters)
                    {
                        var genericParameter = methodDefinition.GenericParameters[0];
                        if (genericParameter.HasConstraints)
                        {
                            var constraint = genericParameter.Constraints[0];
                            var constraintType = constraint.ConstraintType;
                            
                            var type = typeReference;
                            if (typeDefinition.IsArray)
                            {
                                type = ((ArrayType)typeReference).ElementType;
                            }
                            
                            if (type.Is(constraintType))
                            {
                                var genericInstanceMethod = new GenericInstanceMethod(bufferWriter_WriteUnmanagedArray_MethodReference);
                                genericInstanceMethod.GenericArguments.Add(type);

                                methodReference = genericInstanceMethod;
                            }
                        }
                    }
                    else
                    {
                        if (parameterType.Resolve() == typeDefinition)
                        {
                            methodReference = moduleDefinition.ImportReference(methodDefinition);
                            break;
                        }
                    }
                }
            }

            if (methodReference == null)
            {
                if (typeDefinition.IsArray)
                {
                    var type = ((ArrayType)typeReference).ElementType;
                    if (type.IsByte())
                    {
                        methodReference = bufferWriter_WriteByteArray_MethodReference;
                    }

                    if (type.IsStruct())
                    {
                        var genericInstanceMethod = new GenericInstanceMethod(bufferWriter_WriteUnmanagedArray_MethodReference);
                        genericInstanceMethod.GenericArguments.Add(type);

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
                    var type = ((ArrayType)typeReference).ElementType;
                    if (type.IsByte())
                    {
                        methodReference = bufferReader_ReadByteArray_MethodReference;
                    }

                    if (type.IsValueType)
                    {
                        var genericInstanceMethod = new GenericInstanceMethod(bufferReader_ReadUnmanagedArray_MethodReference);
                        genericInstanceMethod.GenericArguments.Add(type);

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

            methodDefinition = new MethodDefinition(NetworkBehaivour_GetHash_Name, MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.HideBySig, networkBehaviour_GetHash_MethodDefinition.ReturnType);
            typeDefinition.Methods.Add(methodDefinition);

            var ilProcessor = methodDefinition.Body.GetILProcessor();
            ilProcessor.Clear();

            var hash = typeDefinition.GetReferenceHash();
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

                var methodId = md.GetReferenceHash();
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

            var body = methodDefinition.Body;
            var ilProcessor = body.GetILProcessor();
            ilProcessor.Clear();

            if (rpcHandlers.Count > 0)
            {
                var trueInstruction = ilProcessor.Create(OpCodes.Nop);
                // if (RpcMessageHelpers.IsRegistered(NetworkBehaviour))
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Call, rpcMessageHelpers_IsRegistered_MethodReference);
                ilProcessor.Emit(OpCodes.Brtrue, trueInstruction);

                foreach (var rpcHandler in rpcHandlers)
                {
                    var md = rpcHandler.methodDefinition;
                    typeDefinition.Methods.Add(md);

                    // RpcMessageHelpers.RegisterRpcReceiveHandler(this, 1, __RpcHandler_Add1);
                    ilProcessor.Emit(OpCodes.Ldarg_0);
                    ilProcessor.Emit(OpCodes.Ldc_I4, unchecked((int)rpcHandler.methodId));
                    ilProcessor.Emit(OpCodes.Ldnull);
                    ilProcessor.Emit(OpCodes.Ldftn, md);
                    ilProcessor.Emit(OpCodes.Newobj, rpcMessageHelpers_RpcReceiveHandlerDelegateCtor_MethodReference);
                    ilProcessor.Emit(OpCodes.Call, rpcMessageHelpers_RegisterRpcReceiveHandler_MethodReference);
                }

                ilProcessor.Append(trueInstruction);
            }

            // base.InitializeRpcs();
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

                    ilProcessor.Emit(OpCodes.Ldarg_0);
                    ilProcessor.Emit(OpCodes.Call, methodReference);
                }
            }

            ilProcessor.Emit(OpCodes.Ret);
            body.Optimize();

            return methodDefinition;
        }

        private CustomAttribute GetAndCheckRpcAttribute(MethodDefinition methodDefinition)
        {
            CustomAttribute attribute = null;

            var voidDefinition = moduleDefinition.TypeSystem.Void.Resolve();
            foreach (var customAttribute in methodDefinition.CustomAttributes)
            {
                var attributeType = customAttribute.AttributeType;
                var isRpcAttribute = attributeType.Is(clientRpcAttribute_TypeReference) || attributeType.Is(serverRpcAttribute_TypeReference) || attributeType.Is(targetRpcAttribute_TypeReference);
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

                    if (methodDefinition.IsGetter || methodDefinition.IsSetter)
                    {
                        log.Error("Rpc method must not be a property getter or setter!", methodDefinition);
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

            if (attribute != null)
            {
                foreach (var customAttribute in methodDefinition.CustomAttributes)
                {
                    if (customAttribute.AttributeType.Name == nameof(AsyncStateMachineAttribute))
                    {
                        log.Error("Rpc method cannot be 'async'", methodDefinition);
                        attribute = null;
                        break;
                    }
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

            // var networkManager = target.NetworkManager;
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Callvirt, networkBehaviour_GetNetworkManager_MethodReference);
            ilProcessor.Emit(OpCodes.Stloc, networkManagerLocIndex);

            // if (networkManger == null || !networkManager.isListening) return
            ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
            ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);
            ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
            ilProcessor.Emit(OpCodes.Callvirt, networkManager_GetIsListening_MethodReference);
            ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);

            var trueInstruction = ilProcessor.Create(OpCodes.Nop);
            if (attribute.AttributeType.Is(serverRpcAttribute_TypeReference) && attribute.GetField(nameof(ServerRpcAttribute.requireOwnership), ServerRpcAttribute.RequireOwnershipDefault))
            {
                // if (target.owner.ownerConnection != connection) return
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Ldfld, networkBehaviour_Owner_FieldReference);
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
            ilProcessor.Emit(OpCodes.Stfld, networkBehaivour_RpcStage_FieldReference);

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
            ilProcessor.Emit(OpCodes.Stfld, networkBehaivour_RpcStage_FieldReference);

            // NetworkBehaviour.rpcContext.Clear()
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldflda, networkBehaviour_RpcContext_FieldReference);
            ilProcessor.Emit(OpCodes.Callvirt, networkBehaviour_RpcContext_Clear_MethodReference);

            ilProcessor.Append(returnInstruction);
            body.Optimize();

            return handler;
        }

        private void InjectAndBlockRpcMethod(MethodDefinition methodDefinition, CustomAttribute attribute, uint methodId)
        {
            var body = methodDefinition.Body;
            var networkManagerLocIndex = body.Variables.Count;
            body.Variables.Add(new VariableDefinition(networkManager_TypeReference));

            var bufferWriterLockIndex = networkManagerLocIndex + 1;
            body.Variables.Add(new VariableDefinition(bufferWriter_TypeReference));

            var ilProcessor = body.GetILProcessor();
            var oriInstructions = new Collection<Instruction>(body.Instructions);
            ilProcessor.Clear();

            var returnInstruction = oriInstructions[oriInstructions.Count - 1];

            // var networkManager = target.networkManager;
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Callvirt, networkBehaviour_GetNetworkManager_MethodReference);
            ilProcessor.Emit(OpCodes.Stloc, networkManagerLocIndex);

            // if (networkManger == null || !networkManager.isListening) return
            ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
            ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);
            ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
            ilProcessor.Emit(OpCodes.Callvirt, networkManager_GetIsListening_MethodReference);
            ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);

            var falseInstruction = ilProcessor.Create(OpCodes.Nop);
            // if (rpcStage == 0)
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldfld, networkBehaivour_RpcStage_FieldReference);
            ilProcessor.Emit(OpCodes.Brtrue, falseInstruction);
            ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);

            var isServerRpc = attribute.AttributeType.Is(serverRpcAttribute_TypeReference);
            if (isServerRpc)
            {
                // if (networkManager.isClient)
                ilProcessor.Emit(OpCodes.Callvirt, networkManager_GetIsClient_MethodReference);
                ilProcessor.Emit(OpCodes.Brfalse, falseInstruction);

                var requireOwnershipInstruction = ilProcessor.Create(OpCodes.Nop);

                var requireOwnership = attribute.GetField(nameof(ServerRpcAttribute.requireOwnership), false);
                if (requireOwnership)
                {
                    // if (!owner.isOwned) {
                    //     Debug.LogError($"Only the owner can invoke a ClientRpc that requires ownership! {methodDefinition.FullName}");
                    //     return
                    // }
                    ilProcessor.Emit(OpCodes.Ldarg_0);
                    ilProcessor.Emit(OpCodes.Ldfld, networkBehaviour_Owner_FieldReference);
                    ilProcessor.Emit(OpCodes.Call, networkObject_GetIsOwned_MethodReference);
                    ilProcessor.Emit(OpCodes.Brtrue, requireOwnershipInstruction);

                    ilProcessor.Emit(OpCodes.Ldstr, $"Only the owner can invoke a ClientRpc that requires ownership! {methodDefinition.FullName}");
                    ilProcessor.Emit(OpCodes.Ldarg_0);
                    ilProcessor.Emit(OpCodes.Callvirt, debug_LogError2_MethodReference);
                    ilProcessor.Emit(OpCodes.Br, returnInstruction);
                }

                ilProcessor.Append(requireOwnershipInstruction);

                // NetworkBehaviour.StartServerRpc()
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Call, networkBehaviour_StartServerRpc_MethodReference);
                ilProcessor.Emit(OpCodes.Stloc, bufferWriterLockIndex);

                // BufferWriter.Write()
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

                // NetworkBehaviour.EndServerRpc()
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Ldloca, bufferWriterLockIndex);
                ilProcessor.Emit(OpCodes.Ldc_I4, unchecked((int)methodId));
                ilProcessor.Emit(OpCodes.Call, networkBehaviour_EndServerRpc_MethodReference);
            }
            else
            {
                var isClientRpc = attribute.AttributeType.Is(clientRpcAttribute_TypeReference);
                // if (networkManager.isServer)
                ilProcessor.Emit(OpCodes.Callvirt, networkManager_GetIsServer_MethodReference);
                ilProcessor.Emit(OpCodes.Brfalse, falseInstruction);

                // NetworkBehaviour.StartClientRpc()/StartTargetRpc()
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Call, isClientRpc ? networkBehaviour_StartClientRpc_MethodReference : networkBehaviour_StartTargetRpc_MethodReference);
                ilProcessor.Emit(OpCodes.Stloc, bufferWriterLockIndex);

                // BufferWriter.Write();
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

                // NetworkBehaviour.EndClientRpc()/EndTargetRpc()
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Ldloca, bufferWriterLockIndex);
                ilProcessor.Emit(OpCodes.Ldc_I4, unchecked((int)methodId));

                bool sendToLocal;
                if (isClientRpc)
                {
                    sendToLocal = attribute.GetField(nameof(ClientRpcAttribute.sendToLocal), ClientRpcAttribute.SendToLocalDefault);
                }
                else
                {
                    sendToLocal = attribute.GetField(nameof(TargetRpcAttribute.sendToLocal), TargetRpcAttribute.SendToLocalDefault);
                }

                ilProcessor.Emit(sendToLocal ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
                if (isClientRpc)
                {
                    var sendToOwner = attribute.GetField(nameof(ClientRpcAttribute.sendToOwner), ClientRpcAttribute.SendToOwnerDefault);
                    ilProcessor.Emit(sendToOwner ? OpCodes.Ldc_I4_1 : OpCodes.Ldc_I4_0);
                    ilProcessor.Emit(OpCodes.Callvirt, networkBehaviour_EndClientRpc_MethodReference);
                }
                else
                {
                    ilProcessor.Emit(OpCodes.Callvirt, networkBehaviour_EndTargetRpc_MethodReference);
                }
            }

            ilProcessor.Append(falseInstruction);

            // if (this.rpcStage == 0) return;
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldfld, networkBehaivour_RpcStage_FieldReference);
            ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);

            if (isServerRpc)
            {
                // if (!this.networkManager.isServer) return
                ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
                ilProcessor.Emit(OpCodes.Call, networkManager_GetIsServer_MethodReference);
                ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);
            }
            else
            {
                // if (!this.networkManager.isClient) return
                ilProcessor.Emit(OpCodes.Ldloc, networkManagerLocIndex);
                ilProcessor.Emit(OpCodes.Call, networkManager_GetIsClient_MethodReference);
                ilProcessor.Emit(OpCodes.Brfalse, returnInstruction);
            }

            // NetworkBehaviour.rpcStage = 0
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Ldc_I4_0);
            ilProcessor.Emit(OpCodes.Stfld, networkBehaivour_RpcStage_FieldReference);

            // user code
            ilProcessor.AppendRange(oriInstructions);
            body.Optimize();
        }

        private void ProcessAttributes()
        {
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (!typeDefinition.IsClass || typeDefinition.IsInterface)
                {
                    continue;
                }

                foreach (var methodDefinition in typeDefinition.Methods)
                {
                    if (!methodDefinition.HasBody || methodDefinition.IsConstructor || !methodDefinition.HasCustomAttributes)
                    {
                        continue;
                    }

                    foreach (var customAttribute in methodDefinition.CustomAttributes)
                    {
                        var attributeType = customAttribute.AttributeType;
                        if (attributeType.Is(serverAttribute_TypeDefinition) || attributeType.Is(clientAttribute_TypeDefinition))
                        {
                            InjectServerClientBlockIL(methodDefinition, customAttribute);
                            break;
                        }

                        if (attributeType.Is(ownedAttribute_TypeDefinition))
                        {
                            var isValid = true;
                            if (!methodDefinition.DeclaringType.Is(networkBehaivour_TypeReference))
                            {
                                log.Warning($"{methodDefinition.Name} is not in NetworkBehaviour, OwnedAttribute will not be injected", methodDefinition);
                                isValid = false;
                            }

                            if (methodDefinition.IsStatic)
                            {
                                log.Warning($"{methodDefinition.Name} is static, OwnedAttribute will not be injected", methodDefinition);
                                isValid = false;
                            }

                            if (isValid)
                            {
                                InjectOwnedBlockIL(methodDefinition, customAttribute);
                            }

                            break;
                        }
                    }
                }
            }
        }

        private void InjectServerClientBlockIL(MethodDefinition methodDefinition, CustomAttribute attribute)
        {
            var body = methodDefinition.Body;

            var oriInstructions = new Collection<Instruction>(body.Instructions);
            var trueInstruction = oriInstructions[0];
            var returnInstruction = oriInstructions[oriInstructions.Count - 1];

            var ilProcessor = body.GetILProcessor();
            ilProcessor.Clear();

            var networkMangerLocIndex = body.Variables.Count;
            body.Variables.Add(new VariableDefinition(networkManager_TypeReference));

            var declaringType = methodDefinition.DeclaringType;
            if (attribute.TryGetField(nameof(ServerClientAttribute.fieldName), out string fieldName))
            {
                var fieldDefinition = declaringType.FindFieldInParent(fieldName, out var findTypeDefinition);
                if (fieldDefinition == null)
                {
                    log.Error($"filed({fieldName}) not found", methodDefinition);
                    goto A;
                }

                if (!fieldDefinition.FieldType.Is(networkManager_TypeReference))
                {
                    log.Error($"filed({fieldName}) not NetworkManager type", methodDefinition);
                    goto A;
                }

                if (findTypeDefinition != declaringType && fieldDefinition.IsPrivate)
                {
                    log.Error($"filed({fieldName}) is private. can't access it", methodDefinition);
                    goto A;
                }

                if (methodDefinition.IsStatic && !fieldDefinition.IsStatic)
                {
                    log.Error($"can't access non-static field({fieldName}) from static method", methodDefinition);
                    goto A;
                }

                if (fieldDefinition.IsStatic)
                {
                    // var networkManager = fieldName;
                    ilProcessor.Emit(OpCodes.Ldsfld, moduleDefinition.ImportReference(fieldDefinition));
                }
                else
                {
                    // var networkManager = this.fieldName;
                    ilProcessor.Emit(OpCodes.Ldarg_0);
                    ilProcessor.Emit(OpCodes.Ldfld, moduleDefinition.ImportReference(fieldDefinition));
                }

                ilProcessor.Emit(OpCodes.Stloc, networkMangerLocIndex);
            }
            else if (attribute.TryGetField(nameof(ServerClientAttribute.propertyName), out string propertyName))
            {
                var propertyDefinition = declaringType.FindPropertyInParent(propertyName, out var findTypeDefinition);
                if (propertyDefinition == null)
                {
                    log.Error($"property({propertyName}) not found", methodDefinition);
                    goto A;
                }

                if (!propertyDefinition.PropertyType.Is(networkManager_TypeReference))
                {
                    log.Error($"property({propertyName}) not NetworkManager type", methodDefinition);
                    goto A;
                }

                var method = propertyDefinition.GetMethod;
                if (method == null)
                {
                    log.Error($"property({propertyName}) not have get method", methodDefinition);
                    goto A;
                }

                if (findTypeDefinition != declaringType && method.IsPrivate)
                {
                    log.Error($"property({propertyName}) is private. can't access it", methodDefinition);
                    goto A;
                }

                if (methodDefinition.IsStatic && !method.IsStatic)
                {
                    log.Error($"can't access non-static property({propertyName}) from static method", methodDefinition);
                    goto A;
                }

                // var networkManager = propertyName/this.propertyName;
                if (!method.IsStatic)
                {
                    ilProcessor.Emit(OpCodes.Ldarg_0);
                }

                ilProcessor.Emit(OpCodes.Callvirt, moduleDefinition.ImportReference(method));
                ilProcessor.Emit(OpCodes.Stloc, networkMangerLocIndex);
            }
            else if (attribute.TryGetField(nameof(ServerClientAttribute.methodName), out string methodName))
            {
                var method = declaringType.FindMethodInParent(methodName, out var findTypeDefinition);
                if (method == null)
                {
                    log.Error($"method({methodName}) not found", methodDefinition);
                    goto A;
                }

                if (!method.ReturnType.Is(networkManager_TypeReference))
                {
                    log.Error($"method({methodName}) not return NetworkManager type", methodDefinition);
                    goto A;
                }

                if (method.HasParameters)
                {
                    log.Error($"method({methodName}) have parameters, this not allowed", methodDefinition);
                    goto A;
                }

                if (findTypeDefinition != declaringType && method.IsPrivate)
                {
                    log.Error($"method({methodName}) is private. can't access it", methodDefinition);
                    goto A;
                }

                if (methodDefinition.IsStatic && !method.IsStatic)
                {
                    log.Error($"can't access non-static method({methodName}) from static method", methodDefinition);
                    goto A;
                }

                // var networkManager = methodName()/this.methodName();
                if (!method.IsStatic)
                {
                    ilProcessor.Emit(OpCodes.Ldarg_0);
                }

                ilProcessor.Emit(OpCodes.Callvirt, moduleDefinition.ImportReference(method));
                ilProcessor.Emit(OpCodes.Stloc, networkMangerLocIndex);
            }
            else
            {
                // var networkManager = NetworkManager.Instance;
                ilProcessor.Emit(OpCodes.Call, networkManager_GetInstance_MethodReference);
                ilProcessor.Emit(OpCodes.Stloc, networkMangerLocIndex);
            }

            var falseInstruction = ilProcessor.Create(OpCodes.Nop);

            // if (networkManager == null)
            ilProcessor.Emit(OpCodes.Ldloc, networkMangerLocIndex);
            ilProcessor.Emit(OpCodes.Brfalse, falseInstruction);

            var isServer = attribute.AttributeType.Is(serverAttribute_TypeDefinition);

            // if (networkManager.isServer/isClient)
            ilProcessor.Emit(OpCodes.Ldloc, networkMangerLocIndex);
            ilProcessor.Emit(OpCodes.Call, isServer ? networkManager_GetIsServer_MethodReference : networkManager_GetIsClient_MethodReference);
            ilProcessor.Emit(OpCodes.Brfalse, falseInstruction);

            ilProcessor.Emit(OpCodes.Br, trueInstruction);

            ilProcessor.Append(falseInstruction);

            if (attribute.GetField(nameof(ServerClientAttribute.log), ServerClientAttribute.LogDefault))
            {
                var type = isServer ? "server" : "client";
                ilProcessor.Emit(OpCodes.Ldstr, $"This method is only available on the {type}! {methodDefinition.FullName}");
                ilProcessor.Emit(OpCodes.Call, debug_LogWarning1_MethodReference);
            }

            InjectParametersAndReturnType(methodDefinition);

            ilProcessor.Emit(OpCodes.Br, returnInstruction);

            A:
            ilProcessor.AppendRange(oriInstructions);
            body.Optimize();
        }

        private void InjectOwnedBlockIL(MethodDefinition methodDefinition, CustomAttribute attribute)
        {
            var body = methodDefinition.Body;

            var oriInstructions = new Collection<Instruction>(body.Instructions);
            var trueInstruction = oriInstructions[0];
            var returnInstruction = oriInstructions[oriInstructions.Count - 1];

            var ilProcessor = body.GetILProcessor();
            ilProcessor.Clear();

            var nopInstruction = ilProcessor.Create(OpCodes.Nop);

            // if (!this.isOwned)
            ilProcessor.Emit(OpCodes.Ldarg_0);
            ilProcessor.Emit(OpCodes.Callvirt, networkBehaviour_GetIsOwned_MethodReference);
            ilProcessor.Emit(OpCodes.Brtrue, nopInstruction);

            var needLog = attribute.GetField(nameof(OwnedAttribute.log), OwnedAttribute.LogDefault);
            if (needLog)
            {
                ilProcessor.Emit(OpCodes.Ldstr, $"This method is only available on the owner! {methodDefinition.FullName}");
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Call, debug_LogWarning2_MethodReference);
            }

            InjectParametersAndReturnType(methodDefinition);
            ilProcessor.Emit(OpCodes.Br, returnInstruction);

            ilProcessor.Append(nopInstruction);
            if (attribute.GetField(nameof(OwnedAttribute.onlyLocalPlayer), OwnedAttribute.OnlyLocalPlayerDefault))
            {
                // if (!this.isLocalPlayer)
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Callvirt, networkBehaviour_GetIsLocalPlayer_MethodReference);
                ilProcessor.Emit(OpCodes.Brtrue, trueInstruction);

                if (needLog)
                {
                    ilProcessor.Emit(OpCodes.Ldstr, $"This method is only available on the local player! {methodDefinition.FullName}");
                    ilProcessor.Emit(OpCodes.Ldarg_0);
                    ilProcessor.Emit(OpCodes.Call, debug_LogWarning2_MethodReference);
                }

                InjectParametersAndReturnType(methodDefinition);
                ilProcessor.Emit(OpCodes.Br, returnInstruction);
            }

            ilProcessor.AppendRange(oriInstructions);
            body.Optimize();
        }

        private void InjectParametersAndReturnType(MethodDefinition methodDefinition)
        {
            var body = methodDefinition.Body;
            var ilProcessor = body.GetILProcessor();
            if (methodDefinition.HasParameters)
            {
                var offset = methodDefinition.IsStatic ? 0 : 1;
                for (var i = 0; i < offset; i++)
                {
                    var parameter = methodDefinition.Parameters[i];
                    if (parameter.IsOut)
                    {
                        var type = (ByReferenceType)parameter.ParameterType;
                        var elementType = type.ElementType;

                        var index = body.Variables.Count;
                        body.Variables.Add(new VariableDefinition(elementType));
                        body.InitLocals = true;

                        ilProcessor.Emit(OpCodes.Ldarg, i + offset);
                        ilProcessor.Emit(OpCodes.Ldloca, index);
                        ilProcessor.Emit(OpCodes.Initobj, elementType);
                        ilProcessor.Emit(OpCodes.Ldloc, index);
                        ilProcessor.Emit(OpCodes.Stobj, elementType);
                    }
                }
            }

            if (methodDefinition.ReturnType.Resolve() != moduleDefinition.TypeSystem.Void.Resolve())
            {
                var index = body.Variables.Count;
                body.Variables.Add(new VariableDefinition(methodDefinition.ReturnType));
                body.InitLocals = true;

                ilProcessor.Emit(OpCodes.Ldloca, index);
                ilProcessor.Emit(OpCodes.Initobj, methodDefinition.ReturnType);
                ilProcessor.Emit(OpCodes.Ldloc, index);
            }
        }

        private MethodDefinition ProcessNetworkBehaviourVariables(TypeDefinition typeDefinition)
        {
            var methodDefinition = typeDefinition.Methods.FirstOrDefault(methodDefinition => methodDefinition.Name == NetworkBehaivour_InitializeVariables_Name);
            if (methodDefinition != null)
            {
                return methodDefinition;
            }

            methodDefinition = new MethodDefinition(NetworkBehaivour_InitializeVariables_Name, MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.Void);
            typeDefinition.Methods.Add(methodDefinition);

            var body = methodDefinition.Body;
            body.Variables.Add(new VariableDefinition(moduleDefinition.TypeSystem.Boolean));

            var ilProcessor = body.GetILProcessor();
            ilProcessor.Clear();

            var beginInstruction = ilProcessor.Create(OpCodes.Nop);
            ilProcessor.Append(beginInstruction);

            var variableCount = 0;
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

                // if({variable} == null) {
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Ldfld, fieldReference);
                ilProcessor.Emit(OpCodes.Ldnull);
                ilProcessor.Emit(OpCodes.Ceq);
                ilProcessor.Emit(OpCodes.Stloc_0);
                ilProcessor.Emit(OpCodes.Ldloc_0);

                var falseInstruction = ilProcessor.Create(OpCodes.Nop);
                ilProcessor.Emit(OpCodes.Brfalse_S, falseInstruction);

                //     Debug.LogError()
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

                // NetworkVariableFields.Add({variable});
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Ldfld, networkBehaivour_NetworkVariables_FieldReference);
                ilProcessor.Emit(OpCodes.Ldarg_0);
                ilProcessor.Emit(OpCodes.Ldfld, fieldReference);
                ilProcessor.Emit(OpCodes.Callvirt, list_NetworkVariableBase_Add_MethodReference);
                ilProcessor.Append(trueInstruction);

                variableCount += 1;
            }

            if (variableCount > 0)
            {
                ilProcessor.InsertBefore(beginInstruction, ilProcessor.Create(OpCodes.Ldarg_0));
                ilProcessor.InsertBefore(beginInstruction, ilProcessor.Create(OpCodes.Ldfld, networkBehaivour_NetworkVariables_FieldReference));
                ilProcessor.InsertBefore(beginInstruction, ilProcessor.Create(OpCodes.Ldc_I4, variableCount));
                ilProcessor.InsertBefore(beginInstruction, ilProcessor.Create(OpCodes.Callvirt, list_NetworkVariableBase_SetCapacity_MethodReference));
            }

            // base.InitializeVariables();
            var baseTypeReference = typeDefinition.BaseType;
            if (baseTypeReference.Is(networkBehaivour_TypeReference))
            {
                var baseTypeDefinition = baseTypeReference.Resolve();
                var parentMethodDefinition = ProcessNetworkBehaviourVariables(baseTypeDefinition);
                if (parentMethodDefinition != null)
                {
                    var baseMethodReference = moduleDefinition.ImportReference(parentMethodDefinition);
                    if (baseTypeDefinition.HasGenericParameters)
                    {
                        var instance = (GenericInstanceType)baseTypeReference;
                        baseMethodReference = baseMethodReference.MakeGenericMethod(instance.GenericArguments.ToArray());
                    }

                    ilProcessor.Emit(OpCodes.Ldarg_0);
                    ilProcessor.Emit(OpCodes.Call, baseMethodReference);
                }
            }

            ilProcessor.Emit(OpCodes.Ret);
            body.Optimize();

            return methodDefinition;
        }

        private void CollectAllNetworkVariableFieldAndResolveGeneric(TypeReference typeReference)
        {
            var dic = new Dictionary<string, TypeReference>();

            while (typeReference != null && typeReference.Name != NetworkBehaviour_Name)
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

                    var genericInstanceType = (GenericInstanceType)type;
                    if (genericInstanceType.GenericArguments.Count != 1)
                    {
                        continue;
                    }

                    var argument = genericInstanceType.GenericArguments[0];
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

        private void ProcessInitializes()
        {
            var networkMessages = new HashSet<TypeDefinition>();
            CollectNetworkMessages(networkMessages);

            var networkVariableSerializers = new HashSet<NetworkVariableSerializer>();
            CollectNetworkMessageSerializations(networkVariableSerializers);

            if (networkMessages.Count == 0 && networkVariableSerializers.Count == 0 && networkVariableArgumentTypes.Count == 0)
            {
                return;
            }

            var initializer_TypeDefinition = new TypeDefinition("__ILPost_Generate", "Initializer", TypeAttributes.AnsiClass | TypeAttributes.NotPublic | TypeAttributes.Sealed | TypeAttributes.Abstract | TypeAttributes.BeforeFieldInit, moduleDefinition.TypeSystem.Object);
            moduleDefinition.Types.Add(initializer_TypeDefinition);

            var initialize_MethodDefinition = new MethodDefinition("Initialize", MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.Void);
            initializer_TypeDefinition.Methods.Add(initialize_MethodDefinition);

            initialize_MethodDefinition.AddRuntimeInitializeOnLoadAttribute(assemblyDefinition);
            initialize_MethodDefinition.AddModuleInitializeAttribute(assemblyDefinition);
            if (isDefineEditor)
            {
                initialize_MethodDefinition.AddInitializeOnLoadAttribute(assemblyDefinition);
            }

            var body = initialize_MethodDefinition.Body;
            var ilProcessor = body.GetILProcessor();
            ilProcessor.Clear();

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
                // if (!initializer_TypeDefinition.CanAccess(typeReference.Resolve()))
                // {
                //     continue;
                // }

                var methodReference = unmanagedNetworkVariableSerializer_Ctor_MethodReference.MakeGenericMethod(typeReference);
                ilProcessor.Emit(OpCodes.Newobj, methodReference);

                var fieldReference = new FieldReference("serializer", fieldType, networkVariableSerialization_TypeReference.MakeGenericInstanceType(typeReference));
                ilProcessor.Emit(OpCodes.Stsfld, fieldReference);
            }

            foreach (var networkMessage in networkMessages)
            {
                var methodReference = new GenericInstanceMethod(networkMessageHandlers_RegisterMessageHandlers_MethodReference);
                methodReference.GenericArguments.Add(networkMessage);

                ilProcessor.Emit(OpCodes.Call, methodReference);
            }

            ilProcessor.Emit(OpCodes.Ret);
            body.Optimize();
        }

        private void CollectNetworkMessageSerializations(ISet<NetworkVariableSerializer> networkVariableSerializers)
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
                        networkVariableSerializers.Add(new NetworkVariableSerializer() { methodReference = methodReference, argument = genericInstanceType.GenericArguments[0] });
                    }
                }
            }
        }

        private void CollectNetworkMessages(ISet<TypeDefinition> networkMessages)
        {
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (!typeDefinition.IsClass || typeDefinition.IsAbstract || typeDefinition.IsInterface)
                {
                    continue;
                }

                if (typeDefinition.Is(inetworkMessage_TypeDefinition))
                {
                    networkMessages.Add(typeDefinition);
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
            networkBehaivour_RpcStage_FieldReference.Resolve().IsFamily = true;
            networkBehaivour_NetworkVariables_FieldReference.Resolve().IsPrivate = true;
            networkBehaviour_StartServerRpc_MethodReference.Resolve().IsFamily = true;
            networkBehaviour_EndServerRpc_MethodReference.Resolve().IsFamily = true;
            networkBehaviour_StartClientRpc_MethodReference.Resolve().IsFamily = true;
            networkBehaviour_EndClientRpc_MethodReference.Resolve().IsFamily = true;
            networkBehaviour_StartTargetRpc_MethodReference.Resolve().IsFamily = true;
            networkBehaviour_EndTargetRpc_MethodReference.Resolve().IsFamily = true;
            networkBehaviour_RpcContext_FieldReference.Resolve().IsFamily = true;
            networkBehaviour_RpcContext_TypeDefinition.IsNestedFamily = true;
            networkBehaviour_Owner_FieldReference.Resolve().IsPublic = true;
            rpcMessageHelpers_TypeDefinition.IsPublic = true;
        }

        // private static uint GetReferenceHash(MemberReference reference)
        // {
        //     var str = string.Format("{0}/{1}", reference.Module.Name, reference.FullName);
        //     return XXHash.ToUint32(str);
        // }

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
}
