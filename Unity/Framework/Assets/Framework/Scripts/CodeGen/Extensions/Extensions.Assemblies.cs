using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;

namespace Framework.CodeGen
{
    public static partial class Extensions
    {
        private const string UnityEditor_Name = nameof(UnityEditor);

        // public static bool IsEditorAssembly(this AssemblyDefinition assemblyDefinition)
        // {
        //     if (assemblyDefinition == null)
        //     {
        //         return false;
        //     }
        //
        //     return assemblyDefinition.MainModule.AssemblyReferences.Any(assemblyReference => assemblyReference.Name.StartsWith(UnityEditor_Name));
        // }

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

        public static ModuleDefinition FindBaseModule(this AssemblyDefinition assemblyDefinition, string moduleName, IAssemblyResolver assemblyResolver)
        {
            var visited = new HashSet<string>();
            return FindBaseModule(assemblyDefinition, moduleName, assemblyResolver, visited);
        }

        private static ModuleDefinition FindBaseModule(AssemblyDefinition assemblyDefinition, string moduleName, IAssemblyResolver assemblyResolver, ISet<string> visited)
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