using System.Collections.Generic;
using Mono.Cecil;
using Unity.CompilationPipeline.Common.Diagnostics;

namespace Framework.CodeGen
{
    public class ILPostProcessorLogger : ILogger {
        private readonly List<DiagnosticMessage> diagnosticMessages = new List<DiagnosticMessage>();
        
        public List<DiagnosticMessage> messages { get { return diagnosticMessages; } }
        
        public void Warning(object message) {
            AddMessage(message, DiagnosticType.Warning, null);
        }

        public void Warning(object message, MemberReference memberReference) {
            AddMessage(message, DiagnosticType.Warning, memberReference);
        }

        public void Error(object message) {
            AddMessage(message, DiagnosticType.Error, null);
        }

        public void Error(object message, MemberReference memberReference) {
            AddMessage(message, DiagnosticType.Error, memberReference);
        }

        public void Clear()
        {
            diagnosticMessages.Clear();
        }

        private void AddMessage(object message, DiagnosticType type, MemberReference memberReference) {
            var diagnosticMessage = new DiagnosticMessage();
            diagnosticMessage.MessageData = memberReference != null ? string.Format("{0} at:{1}", message, memberReference) : message.ToString();
            diagnosticMessage.DiagnosticType = type;

            diagnosticMessages.Add(diagnosticMessage);
        }
    }
}