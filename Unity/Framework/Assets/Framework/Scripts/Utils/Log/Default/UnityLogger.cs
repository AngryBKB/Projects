#if UNITY_5_3_OR_NEWER
namespace Framework.Logger
{
    public class UnityLogger : ILogger
    {
        private readonly UnityEngine.ILogger logger = UnityEngine.Debug.unityLogger;

        public bool logEnabled
        {
            get
            {
                return logger.logEnabled;
            }
            set
            {
                logger.logEnabled = value;
            }
        }

        public LogType filterLogType
        {
            get
            {
                return (LogType)logger.filterLogType;
            }
            set
            {
                logger.filterLogType = (UnityEngine.LogType)value;
            }
        }

        public UnityLogger()
        {
            logEnabled = true;
            filterLogType = LogType.Log;
        }

        public bool IsLogTypeAllowed(LogType logType)
        {
            return logger.IsLogTypeAllowed((UnityEngine.LogType)logType);
        }

        public void Log(LogType logType, object message)
        {
            logger.Log((UnityEngine.LogType)logType, message);
        }
        
        #if UNITY_5_3_OR_NEWER
        public void Log(LogType logType, object message, UnityEngine.Object context)
        {
            logger.Log((UnityEngine.LogType)logType, message, context);
        }
        #endif

        [JetBrains.Annotations.StringFormatMethod("format")]
        public void LogFormat(LogType logType, string format, params object[] args)
        {
            logger.LogFormat((UnityEngine.LogType)logType, format, args);
        }
    }
}
#endif