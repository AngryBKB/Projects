using System.Text;
namespace Framework.Logger
{
    public class UnityLogger : ILogger
    {
        private readonly StringBuilder buffer = new StringBuilder(4096);

        private readonly UnityEngine.ILogger logger = UnityEngine.Debug.unityLogger;

        private static UnityEngine.LogType ToUnityLogType(LogType logType)
        {
            switch (logType)
            {
                case LogType.Error:
                    return UnityEngine.LogType.Error;
                case LogType.Warning:
                    return UnityEngine.LogType.Warning;
                case LogType.Debug:
                    return UnityEngine.LogType.Log;
                case LogType.Exception:
                    return UnityEngine.LogType.Exception;
                default:
                    return UnityEngine.LogType.Log;
            }
        }

        public void Log(in LogEntry logEntry)
        {
            buffer.Clear();
            logEntry.Format(buffer);
            logger.Log(ToUnityLogType(logEntry.logType), (object)buffer.ToString(), logEntry.context as UnityEngine.Object);
        }

        public void Dispose()
        {
            // Do nothing
        }
    }
}