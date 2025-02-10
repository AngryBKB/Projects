using System.Collections.Generic;
using System.IO;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Unity.CompilationPipeline.Common.Diagnostics;
using Unity.CompilationPipeline.Common.ILPostProcessing;

namespace Framework.CodeGen
{
    public static class CodeGenHelpers
    {
        public static AssemblyDefinition ReadAssemblyDefinition(ICompiledAssembly compiledAssembly, out IAssemblyResolver assemblyResolver)
        {
            var resolver = new PostAssemblyResolver(compiledAssembly);
            
            var reader = new ReaderParameters();
            reader.AssemblyResolver = resolver;
            reader.ReadingMode = ReadingMode.Immediate;
            reader.ReadSymbols = true;
            reader.SymbolReaderProvider = new PortablePdbReaderProvider();
            reader.SymbolStream = new MemoryStream(compiledAssembly.InMemoryAssembly.PdbData);
            reader.ReflectionImporterProvider = new PostProcessorReflectionImporterProvider();

            var peStream = new MemoryStream(compiledAssembly.InMemoryAssembly.PeData);
            var assemblyDefinition = AssemblyDefinition.ReadAssembly(peStream, reader);
            resolver.SetCurrentAssemblyDefinition(assemblyDefinition);

            assemblyResolver = resolver;
            return assemblyDefinition;
        }

        public static ILPostProcessResult WriteAssemblyDefinition(AssemblyDefinition assemblyDefinition, List<DiagnosticMessage> messages)
        {
            using var peStream = new MemoryStream();
            using var pdbStream = new MemoryStream();

            var writer = new WriterParameters();
            writer.WriteSymbols = true;
            writer.SymbolWriterProvider = new PortablePdbWriterProvider();
            writer.SymbolStream = pdbStream;

            assemblyDefinition.RemoveRecursiveReferences();
            assemblyDefinition.Write(peStream, writer);

            return new ILPostProcessResult(new InMemoryAssembly(peStream.ToArray(), pdbStream.ToArray()), messages);
        }
    }
}