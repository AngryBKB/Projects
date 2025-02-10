using System.Collections.Generic;
using Mono.Cecil;
using Unity.CompilationPipeline.Common.Diagnostics;

namespace Framework.CodeGen {
    public interface ILogger {
        List<DiagnosticMessage> messages { get; }
        void Warning(object message);
        void Warning(object message, MemberReference memberReference);
        void Error(object message);
        void Error(object message, MemberReference memberReference);
        void Clear();
    }
}