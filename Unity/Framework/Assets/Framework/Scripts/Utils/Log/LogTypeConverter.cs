namespace Framework.Logger
{
    public static class LogTypeConverter
    {
        public static UnityEngine.LogType ToUnityLogType(LogType logType)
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
        
        public static LogType FromUnityLogType(UnityEngine.LogType logType)
        {
            switch (logType)
            {
                case UnityEngine.LogType.Error:
                    return LogType.Error;
                case UnityEngine.LogType.Warning:
                    return LogType.Warning;
                case UnityEngine.LogType.Log:
                    return LogType.Debug;
                case UnityEngine.LogType.Exception:
                    return LogType.Exception;
                default:
                    return LogType.Debug;
            }
        }
    }
}