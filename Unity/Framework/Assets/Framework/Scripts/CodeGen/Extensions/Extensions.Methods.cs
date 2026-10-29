using System.Linq;
using Framework.Initialize;
using Mono.Cecil;
using Mono.Cecil.Rocks;
using UnityEditor;
using UnityEngine;

namespace Framework.CodeGen
{
    public static partial class Extensions
    {
        public static CustomAttribute FindCustomAttribute(this MethodDefinition methodDefinition, string name)
        {
            if (methodDefinition != null && methodDefinition.HasCustomAttributes)
            {
                return methodDefinition.CustomAttributes.FirstOrDefault(customAttribute => customAttribute.AttributeType.Name == name);
            }

            return null;
        }
        
        public static MethodReference MakeGenericMethod(this MethodReference methodReference, params TypeReference[] arguments)
        {
            var reference = new MethodReference(methodReference.Name, methodReference.ReturnType);
            reference.DeclaringType = methodReference.DeclaringType.MakeGenericInstanceType(arguments);
            reference.HasThis = methodReference.HasThis;
            reference.ExplicitThis = methodReference.ExplicitThis;
            reference.CallingConvention = methodReference.CallingConvention;

            foreach (var parameter in methodReference.Parameters)
            {
                reference.Parameters.Add(new ParameterDefinition(parameter.ParameterType));
            }

            foreach (var parameter in methodReference.GenericParameters)
            {
                reference.GenericParameters.Add(new GenericParameter(parameter.Name, reference));
            }

            return reference;
        }
        
        public static void AddRuntimeInitializeOnLoadAttribute(this MethodDefinition methodDefinition, AssemblyDefinition assemblyDefinition, RuntimeInitializeLoadType loadType = RuntimeInitializeLoadType.BeforeSceneLoad)
        {
            var moduleDefinition = assemblyDefinition.MainModule;
            var typeReference = moduleDefinition.ImportReference(typeof(RuntimeInitializeOnLoadMethodAttribute));
            var typeDefinition = typeReference.Resolve();
            var ctor = typeDefinition.GetConstructors().Last();
            if (ctor == null)
            {
                return;
            }

            var attribute = new CustomAttribute(moduleDefinition.ImportReference(ctor));
            attribute.ConstructorArguments.Add(new CustomAttributeArgument(assemblyDefinition.MainModule.ImportReference(typeof(RuntimeInitializeLoadType)), loadType));
            methodDefinition.CustomAttributes.Add(attribute);
        }

        public static void AddInitializeOnLoadAttribute(this MethodDefinition methodDefinition, AssemblyDefinition assemblyDefinition)
        {
            // if (!assemblyDefinition.IsEditorAssembly())
            // {
            //     return;
            // }
            
            methodDefinition.AddCustomAttribute<InitializeOnLoadAttribute>(assemblyDefinition);
        }

        public static void AddModuleInitializeAttribute(this MethodDefinition methodDefinition, AssemblyDefinition assemblyDefinition)
        {
            methodDefinition.AddCustomAttribute<ModuleInitializeAttribute>(assemblyDefinition);
        }

        public static CustomAttribute AddCustomAttribute<T>(this MethodDefinition methodDefinition, AssemblyDefinition assemblyDefinition)
        {
            var moduleDefinition = assemblyDefinition.MainModule;
            var typeReference = moduleDefinition.ImportReference(typeof(T));
            var typeDefinition = typeReference.Resolve();
            var ctor = typeDefinition.FindCtor();
            if (ctor == null)
            {
                return null;
            }

            var attribute = new CustomAttribute(moduleDefinition.ImportReference(ctor));
            methodDefinition.CustomAttributes.Add(attribute);
            return attribute;
        }
    }
}