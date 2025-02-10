using System;
using System.Collections.Generic;
using Mono.Cecil;
using Mono.Cecil.Rocks;

namespace Framework.CodeGen
{
    public static class Extensions
    {
        public static bool Is<T>(this TypeDefinition typeDefinition)
        {
            return typeDefinition.Is(typeof(T));
        }

        public static bool Is(this TypeDefinition typeDefinition, Type type)
        {
            return typeDefinition.Is(type.FullName);
        }

        public static bool Is(this TypeDefinition typeDefinition, string fullName)
        {
            return typeDefinition != null && typeDefinition.IsClass && typeDefinition.FullName == fullName;
        }

        public static bool IsDerivedFrom<T>(this TypeDefinition typeDefinition)
        {
            return typeDefinition.IsDerivedFrom(typeof(T));
        }

        public static bool IsDerivedFrom(this TypeDefinition typeDefinition, Type type)
        {
            return typeDefinition.IsDerivedFrom(type.FullName);
        }

        public static bool IsDerivedFrom(this TypeDefinition typeDefinition, string fullName)
        {
            if (typeDefinition == null)
            {
                return false;
            }
            
            var parent = typeDefinition.BaseType;
            while (parent != null)
            {
                var parentTypeDefinition = parent.Resolve();
                if (parentTypeDefinition.Is(fullName))
                {
                    return true;
                }

                parent = parentTypeDefinition.BaseType;
            }
            
            return false;
        }

        public static bool IsInterface<T>(this TypeDefinition typeDefinition)
        {
            return typeDefinition.IsInterface(typeof(T));
        }

        public static bool IsInterface(this TypeDefinition typeDefinition, Type type)
        {
            return typeDefinition.IsInterface(type.FullName);
        }

        public static bool IsInterface(this TypeDefinition typeDefinition, string fullName)
        {
            return typeDefinition != null && typeDefinition.IsInterface && typeDefinition.FullName == fullName;
        }

        public static bool HasInterface<T>(this TypeDefinition typeDefinition)
        {
            return typeDefinition.HasInterface(typeof(T));
        }

        public static bool HasInterface(this TypeDefinition typeDefinition, Type type)
        {
            return typeDefinition.HasInterface(type.FullName);
        }

        public static bool HasInterface(this TypeDefinition typeDefinition, string fullName)
        {
            var type = typeDefinition;
            while (type != null)
            {
                var interfaces = type.Interfaces;
                foreach (var i in interfaces)
                {
                    if (i.InterfaceType.FullName == fullName)
                    {
                        return true;
                    }
                }

                var baseType = type.BaseType;
                if (baseType != null)
                {
                    type = baseType.Resolve();
                }
                else
                {
                    break;
                }
            }

            return false;
        }

        public static T GetField<T>(this CustomAttribute attribute, string name, T defaultValue)
        {
            foreach (var field in attribute.Fields)
            {
                if (field.Name == name)
                {
                    return (T)field.Argument.Value;
                }
            }

            return defaultValue;
        }

        public static bool TryGetField<T>(this CustomAttribute attribute, string name, out T value)
        {
            foreach (var field in attribute.Fields)
            {
                if (field.Name == name)
                {
                    try
                    {
                        value = (T)field.Argument.Value;
                        return true;
                    }
                    catch
                    {
                        // ignored
                    }
                }
            }
            
            value = default;
            return false;
        }

        public static void RemoveRecursiveReferences(this AssemblyDefinition assemblyDefinition)
        {
            var name = assemblyDefinition.Name.Name;
            var assemblyReferences = assemblyDefinition.MainModule.AssemblyReferences;
            var count = assemblyReferences.Count;
            for (var i = 0; i < count; i++)
            {
                var assemblyReference = assemblyReferences[i];
                if (assemblyReference.Name == name)
                {
                    assemblyReferences.RemoveAt(i);
                    break;
                }
            }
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

        public static ModuleDefinition FindBaseModule(this AssemblyDefinition assemblyDefinition, string moduleName, IAssemblyResolver assemblyResolver)
        {
            var visited = new HashSet<string>();
            return FindBaseModule(assemblyDefinition, moduleName, assemblyResolver, visited);
        }

        private static ModuleDefinition FindBaseModule(AssemblyDefinition assemblyDefinition, string moduleName, IAssemblyResolver assemblyResolver, HashSet<string> visited)
        {
            foreach (var moduleDefinition in assemblyDefinition.Modules)
            {
                if (moduleDefinition == null)
                {
                    continue;
                }

                if (moduleDefinition.Name == moduleName)
                {
                    return moduleDefinition;
                }
            }

            foreach (var assemblyNameReference in assemblyDefinition.MainModule.AssemblyReferences)
            {
                if (assemblyNameReference == null)
                {
                    continue;
                }

                if (visited.Contains(assemblyNameReference.Name))
                {
                    continue;
                }

                visited.Add(assemblyNameReference.Name);

                var assembly = assemblyResolver.Resolve(assemblyNameReference);
                if (assembly == null)
                {
                    continue;
                }

                var moduleDefinition = FindBaseModule(assembly, moduleName, assemblyResolver, visited);
                if (moduleDefinition != null)
                {
                    return moduleDefinition;
                }
            }
            
            return null;
        }
    }
}