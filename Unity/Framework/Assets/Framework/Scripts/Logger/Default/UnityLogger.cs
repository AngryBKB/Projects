using System.Text;

namespace Framework.Logger
{
    public class UnityLogger : ILogger
    {
        private readonly StringBuilder buffer = new StringBuilder(4096);

        private readonly UnityEngine.ILogger logger = UnityEngine.Debug.unityLogger;

        public void Log(in LogEntry logEntry)
        {
            buffer.Clear();
            logEntry.Format(buffer);
            logger.Log(LogTypeConverter.ToUnityLogType(logEntry.logType), (object)buffer.ToString(), logEntry.context as UnityEngine.Object);
        }

        public void Dispose()
        {
            // Do nothing
        }
    }
}