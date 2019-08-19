using System;
using Object = UnityEngine.Object;

public static class Log {
    public static void Debug(object message, Object context = null) {
        UnityEngine.Debug.Log(message, context);
    }

    public static void DebugFormat(string format, params object[] args) {
        UnityEngine.Debug.LogFormat(format, args);
    }

    public static void Warning(object message, Object contenxt = null) {
        UnityEngine.Debug.LogWarning(message, contenxt);
    }

    public static void WarningFormat(string format, params object[] args) {
        UnityEngine.Debug.LogWarningFormat(format, args);
    }

    public static void Error(object message, Object context = null) {
        UnityEngine.Debug.LogError(message, context);
    }

    public static void ErrorFormat(string format, params object[] args) {
        UnityEngine.Debug.LogErrorFormat(format, args);
    }

    public static void Exception(Exception exception, Object context = null) {
        UnityEngine.Debug.LogException(exception, context);
    }
}