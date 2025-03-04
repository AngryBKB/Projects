using System;
using Mono.Cecil;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Unity.CompilationPipeline.Common.ILPostProcessing;

namespace Framework.CodeGen
{
    public class PostAssemblyResolver : IAssemblyResolver
    {
        private readonly ICompiledAssembly compiledAssembly;
        private AssemblyDefinition currentAssembly;
        private readonly Dictionary<string, AssemblyDefinition> assemblyCache = new Dictionary<string, AssemblyDefinition>();
        private readonly Dictionary<string, string> fileNameCache = new Dictionary<string, string>();

        public PostAssemblyResolver(ICompiledAssembly compiledAssembly)
        {
            this.compiledAssembly = compiledAssembly;
        }

        public AssemblyDefinition Resolve(AssemblyNameReference name)
        {
            return Resolve(name, new ReaderParameters() { ReadingMode = ReadingMode.Deferred });
        }

        public AssemblyDefinition Resolve(AssemblyNameReference name, ReaderParameters parameters)
        {
            lock (assemblyCache)
            {
                if (compiledAssembly.Name == name.Name)
                {
                    return currentAssembly;
                }

                if (!fileNameCache.TryGetValue(name.Name, out var fileName))
                {
                    fileName = FindFile(name.Name);
                    fileNameCache.Add(name.Name, fileName);
                }

                if (fileName == null)
                {
                    return null;
                }

                var lastWriteTime = File.GetLastWriteTime(fileName);
                var cacheKey = fileName + lastWriteTime;
                if (assemblyCache.TryGetValue(cacheKey, out var result))
                {
                    return result;
                }

                // otherwise resolve and cache a new assembly
                parameters.AssemblyResolver = this;
                var ms = MemoryStreamFor(fileName);

                var pdb = fileName + ".pdb";
                if (File.Exists(pdb))
                {
                    parameters.SymbolStream = MemoryStreamFor(pdb);
                }

                var assemblyDefinition = AssemblyDefinition.ReadAssembly(ms, parameters);
                assemblyCache.TryAdd(cacheKey, assemblyDefinition);
                return assemblyDefinition;
            }
        }

        private static MemoryStream MemoryStreamFor(string fileName)
        {
            return Retry(10, TimeSpan.FromSeconds(1), () =>
            {
                byte[] byteArray;
                using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    byteArray = new byte[fs.Length];
                    var readLength = fs.Read(byteArray, 0, (int)fs.Length);
                    if (readLength != fs.Length)
                    {
                        throw new InvalidOperationException("File read length is not full length of file.");
                    }
                }

                return new MemoryStream(byteArray);
            });
        }

        private static MemoryStream Retry(int retryCount, TimeSpan waitTime, Func<MemoryStream> func)
        {
            try
            {
                return func();
            }
            catch (IOException)
            {
                if (retryCount == 0)
                {
                    throw;
                }

                Console.WriteLine($"Caught IO Exception, trying {retryCount} more times");
                Thread.Sleep(waitTime);
                return Retry(retryCount - 1, waitTime, func);
            }
        }

        private string FindFile(string name)
        {
            foreach (var r in compiledAssembly.References)
            {
                if (Path.GetFileNameWithoutExtension(r) == name)
                {
                    return r;
                }
            }

            var dllName = string.Format("{0}.dll", name);
            foreach (var parentDir in compiledAssembly.References.Select(Path.GetDirectoryName).Distinct())
            {
                var candidate = Path.Combine(parentDir, dllName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            return null;
        }

        public void SetCurrentAssemblyDefinition(AssemblyDefinition assemblyDefinition)
        {
            currentAssembly = assemblyDefinition;
        }

        public void Dispose()
        {
            // TODO release managed resources here
        }
    }
}