using System;
using System.IO;
using System.Linq;
using Framework.CodeGen;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
using System.Collections.Generic;
using Unity.CompilationPipeline.Common.ILPostProcessing;
using UnityEngine.Pool;

namespace Framework.GameplayAbilities.CodeGen
{
    public class GameplayAbilitiesILPP : ILPostProcessor
    {
        private bool isFrameworkGameplayAbilitiesAssembly;
        private AssemblyDefinition assemblyDefinition;
        private ModuleDefinition moduleDefinition;
        private IAssemblyResolver assemblyResolver;
        private ModuleDefinition abilitiesModuleDefinition;

        private TypeReference type_TypeReference;
        private TypeReference attributeSet_TypeReference;
        private FieldReference attributeSet_TypeMaps_FieldReference;
        private MethodReference addGameplayAttributeMap_MethodReference;
        private MethodReference addGameplayAttributeData_MethodReference;

        private MethodReference gameplayAttribute_Constructor_TypeReference;
        private TypeReference gameplayAttributeDefinition_TypeReference;

        private TypeReference gameplayAbilityTargetActor_TypeReference;
        private TypeReference gameplayCueNotify_Actor_TypeReference;
        
        private MethodReference type_RuntimeTypeHandle_MethodReference;

        private MethodReference dictionary_TypeMaps_Add_MethodReference;

        private const string Framework_GameplayAbilities_Assembly_Name = "Framework.GameplayAbilities";
        private const string Framework_GameplayAbilities_Module_Name = "Framework.GameplayAbilities.dll";
        
        private readonly ILogger log = new ILPostProcessorLogger();

        public override ILPostProcessor GetInstance()
        {
            return this;
        }

        public override bool WillProcess(ICompiledAssembly compiledAssembly)
        {
            return compiledAssembly.Name == Framework_GameplayAbilities_Assembly_Name || compiledAssembly.References.Any(file => Path.GetFileNameWithoutExtension(file) == Framework_GameplayAbilities_Assembly_Name);
        }

        public override ILPostProcessResult Process(ICompiledAssembly compiledAssembly)
        {
            isFrameworkGameplayAbilitiesAssembly = compiledAssembly.Name == Framework_GameplayAbilities_Assembly_Name;

            assemblyDefinition = CodeGenHelpers.ReadAssemblyDefinition(compiledAssembly, out assemblyResolver);
            moduleDefinition = assemblyDefinition.MainModule;
            if (moduleDefinition != null)
            {
                abilitiesModuleDefinition = assemblyDefinition.FindBaseModule(Framework_GameplayAbilities_Module_Name, assemblyResolver);
                if (abilitiesModuleDefinition != null)
                {
                    ImportReferences();
                    ProcessAttributeSets();
                    ProcessGameplayAbilityTargetActors();
                    ProcessGameplayCueNotifyActors();
                    ProcessAccess();
                }
            }

            return CodeGenHelpers.WriteAssemblyDefinition(assemblyDefinition, log.messages);
        }

        private void ImportReferences()
        {
            foreach (var typeDefinition in abilitiesModuleDefinition.GetAllTypes())
            {
                var name = typeDefinition.Name;
                if (attributeSet_TypeReference == null && name == nameof(AttributeSet))
                {
                    attributeSet_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                    foreach (var fieldDefinition in typeDefinition.Fields)
                    {
                        switch (fieldDefinition.Name)
                        {
                            case nameof(AttributeSet.typeMaps):
                                attributeSet_TypeMaps_FieldReference = moduleDefinition.ImportReference(fieldDefinition);
                                break;
                        }
                    }
                    
                    foreach (var methodDefinition in typeDefinition.Methods)
                    {
                        switch (methodDefinition.Name)
                        {
                            case nameof(AttributeSet.AddGameplayAttributeData):
                                addGameplayAttributeData_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                                break;
                            case nameof(AttributeSet.AddGameplayAttributeMap):
                                addGameplayAttributeMap_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                                break;
                        }
                    }
                }
                else if (gameplayAttributeDefinition_TypeReference == null && name == nameof(GameplayAttributeDefinition))
                {
                    gameplayAttributeDefinition_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                }
                else if (gameplayAbilityTargetActor_TypeReference == null && name == nameof(GameplayAbilityTargetActor))
                {
                    gameplayAbilityTargetActor_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                }
                else if (gameplayCueNotify_Actor_TypeReference == null && name == nameof(GameplayCueNotify_Actor))
                {
                    gameplayCueNotify_Actor_TypeReference = moduleDefinition.ImportReference(typeDefinition);
                }
                else if (name == nameof(GameplayAttribute))
                {
                    var methodDefinition = typeDefinition.GetConstructors().FirstOrDefault(md =>
                    {
                        if (md.Parameters.Count != 2)
                        {
                            return false;
                        }

                        if (md.Parameters[0].ParameterType.Resolve() != moduleDefinition.TypeSystem.String.Resolve())
                        {
                            return false;
                        }

                        if (md.Parameters[1].ParameterType.Resolve() != moduleDefinition.TypeSystem.String.Resolve())
                        {
                            return false;
                        }
                        
                        return true;
                    });

                    gameplayAttribute_Constructor_TypeReference = moduleDefinition.ImportReference(methodDefinition);
                }
            }

            type_TypeReference = moduleDefinition.ImportReference(typeof(Type));
            var type_TypeDefinition = type_TypeReference.Resolve();
            foreach (var methodDefinition in type_TypeDefinition.Methods)
            {
                if (methodDefinition.Name == nameof(Type.GetTypeFromHandle))
                {
                    type_RuntimeTypeHandle_MethodReference = moduleDefinition.ImportReference(methodDefinition);
                    break;
                }
            }

            var type = typeof(Dictionary<string, Type>);
            dictionary_TypeMaps_Add_MethodReference = moduleDefinition.ImportReference(type.GetMethod("Add"));
        }

        private void ProcessAttributeSets()
        {
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (typeDefinition.Is(attributeSet_TypeReference))
                {
                    ProcessAttributeSet(typeDefinition);
                }
            }
        }

        private void ProcessAttributeSet(TypeDefinition typeDefinition)
        {
            MethodDefinition constructor;
            var constructors = typeDefinition.GetConstructors();
            {
                var cs = constructors.Where(c => !c.IsStatic).ToArray();
                if (cs.Length == 0)
                {
                    log.Error("invalid constructor", typeDefinition);
                    return;
                }

                if (cs.Length > 1)
                {
                    log.Error("AttributeSet cannot have a custom constructor", typeDefinition);
                    return;
                }
                
                constructor = cs[0];
                if (constructor.HasParameters)
                {
                    log.Error("AttributeSet cannot have a custom constructor", typeDefinition);
                    return;
                }
            }
            
            MethodDefinition staticConstructor;
            {
                var cs = typeDefinition.GetConstructors().Where(c => c.IsStatic).ToArray();
                if (cs.Length == 0)
                {
                    staticConstructor = new MethodDefinition(".cctor", MethodAttributes.Private | MethodAttributes.HideBySig | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName | MethodAttributes.Static, moduleDefinition.TypeSystem.Void);
                    typeDefinition.Methods.Add(staticConstructor);
                }
                else
                {
                    staticConstructor = cs[0];
                    staticConstructor.Body.GetILProcessor().RemoveAt(staticConstructor.Body.Instructions.Count - 1);
                }
            }

            var ilProcessor = constructor.Body.GetILProcessor();
            ilProcessor.RemoveAt(constructor.Body.Instructions.Count - 1);

            var staticIlProcessor = staticConstructor.Body.GetILProcessor();
            
            var typeVariableLocIndex = staticIlProcessor.Body.Variables.Count;
            staticIlProcessor.Body.Variables.Add(new VariableDefinition(type_TypeReference));

            var typeReference = moduleDefinition.ImportReference(typeDefinition);
            staticIlProcessor.Emit(OpCodes.Ldtoken, typeReference);
            staticIlProcessor.Emit(OpCodes.Callvirt, type_RuntimeTypeHandle_MethodReference);
            staticIlProcessor.Emit(OpCodes.Stloc, typeVariableLocIndex);
            
            staticIlProcessor.Emit(OpCodes.Ldsfld, attributeSet_TypeMaps_FieldReference);
            staticIlProcessor.Emit(OpCodes.Ldstr, typeDefinition.FullName);
            staticIlProcessor.Emit(OpCodes.Ldloc, typeVariableLocIndex);
            staticIlProcessor.Emit(OpCodes.Callvirt, dictionary_TypeMaps_Add_MethodReference);
            
            var cachedAttributeNames = ListPool<string>.Get();

            foreach (var fieldDefinition in typeDefinition.Fields)
            {
                if (!fieldDefinition.FieldType.Is(gameplayAttributeDefinition_TypeReference))
                {
                    continue;
                }

                if (!fieldDefinition.IsStatic)
                {
                    log.Error($"GameplayAttributeDefinition field({fieldDefinition.Name}) must be static", typeDefinition);
                }

                ilProcessor.Emit(OpCodes.Ldarg_0);
                
                ilProcessor.Emit(OpCodes.Ldstr, typeDefinition.FullName);
                ilProcessor.Emit(OpCodes.Ldstr, fieldDefinition.Name);
                ilProcessor.Emit(OpCodes.Newobj, gameplayAttribute_Constructor_TypeReference);
                
                ilProcessor.Emit(OpCodes.Call, addGameplayAttributeData_MethodReference);
                
                staticIlProcessor.Emit(OpCodes.Ldloc, typeVariableLocIndex);
                staticIlProcessor.Emit(OpCodes.Ldstr, fieldDefinition.Name);
                staticIlProcessor.Emit(OpCodes.Call, addGameplayAttributeMap_MethodReference);

                cachedAttributeNames.Add(fieldDefinition.Name);
            }

            var parent = typeDefinition.BaseType;
            while (parent != null && parent.Is(attributeSet_TypeReference))
            {
                var parentTypeDefinition = parent.Resolve();
                if (parentTypeDefinition != null)
                {
                    foreach (var fieldDefinition in parentTypeDefinition.Fields)
                    {
                        if (!fieldDefinition.FieldType.Is(gameplayAttributeDefinition_TypeReference))
                        {
                            continue;
                        }
                        
                        if (cachedAttributeNames.Contains(fieldDefinition.Name))
                        {
                            log.Error($"GameplayAttributeDefinition field({fieldDefinition.Name}) is already defined in parent({parentTypeDefinition.FullName})", typeDefinition);
                            goto A;
                        }
                    }
                    
                    parent = parentTypeDefinition.BaseType;
                }
                else
                {
                    break;
                }
            }
            
            A:
            ListPool<string>.Release(cachedAttributeNames);

            ilProcessor.Emit(OpCodes.Ret);
            ilProcessor.Body.Optimize();
            
            staticIlProcessor.Emit(OpCodes.Ret);
            staticIlProcessor.Body.Optimize();
        }

        private void ProcessGameplayAbilityTargetActors()
        {
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (typeDefinition.Is(gameplayAbilityTargetActor_TypeReference))
                {
                    ProcessGameplayAbilityTargetActor(typeDefinition);
                }
            }
        }

        private void ProcessGameplayAbilityTargetActor(TypeDefinition typeDefinition)
        {
            var methodDefinition = typeDefinition.FindMethod(nameof(GameplayAbilityTargetActor.GetCode));
            if (methodDefinition == null)
            {
                methodDefinition = new MethodDefinition(nameof(GameplayAbilityTargetActor.GetCode), MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.UInt32);
                typeDefinition.Methods.Add(methodDefinition);
            }
            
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

        private void ProcessGameplayCueNotifyActors()
        {
            foreach (var typeDefinition in moduleDefinition.GetAllTypes())
            {
                if (typeDefinition.Is(gameplayCueNotify_Actor_TypeReference))
                {
                    ProcessGameplayCueNotifyActor(typeDefinition);
                }
            }
        }
        
        private void ProcessGameplayCueNotifyActor(TypeDefinition typeDefinition)
        {
            var methodDefinition = typeDefinition.FindMethod(nameof(GameplayCueNotify_Actor.GetCode));
            if (methodDefinition == null)
            {
                methodDefinition = new MethodDefinition(nameof(GameplayCueNotify_Actor.GetCode), MethodAttributes.Family | MethodAttributes.Virtual | MethodAttributes.HideBySig, moduleDefinition.TypeSystem.UInt32);
                typeDefinition.Methods.Add(methodDefinition);
            }
            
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
        
        private void ProcessAccess()
        {
            if (!isFrameworkGameplayAbilitiesAssembly)
            {
                return;
            }
            
            attributeSet_TypeMaps_FieldReference.Resolve().IsFamily = true;
            addGameplayAttributeMap_MethodReference.Resolve().IsFamily = true;
            addGameplayAttributeData_MethodReference.Resolve().IsFamily = true;
        }
        

    }
}