using System;
using UnityEditor;
using UnityEditor.Compilation;

namespace Examples.Editor
{
    [InitializeOnLoad]
    public static class CompileListener
    {
        public static event Action onCompilationStarted;
        public static event Action onCompileFinished;
        
        static CompileListener()
        {
            CompilationPipeline.compilationStarted += CompilationStarted;
            CompilationPipeline.compilationFinished += CompilationFinished;
        }

        private static void CompilationStarted(object _)
        {
            if (onCompilationStarted != null)
            {
                onCompilationStarted();
            }
        }

        private static void CompilationFinished(object _)
        {
            if (onCompileFinished != null)
            {
                onCompileFinished();
            }
        }
    }
}