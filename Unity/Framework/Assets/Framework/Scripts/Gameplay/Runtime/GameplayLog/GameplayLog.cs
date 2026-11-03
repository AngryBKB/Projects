using System;
using Framework.Logger;
using JetBrains.Annotations;

namespace Framework.Gameplay
{
    public static class GameplayLog
    {
        public static bool IsDebugAllowed()
        {
            return Log.IsLogTypeAllowed(LogType.Debug);
        }
        
        public static void Debug(object message)
        {
            Log.Debug(message);
        }
        
        [StringFormatMethod("format")]
        public static void Debug(string format)
        {
            Log.Debug(format);
        }
 
        [StringFormatMethod("format")]
        public static void Debug(string format, params object[] args)
        {
            Log.DebugFormat(format, args);
        }
        
        public static bool IsWarningAllowed()
        {
            return Log.IsLogTypeAllowed(LogType.Warning);
        }

        public static void Warning(object message)
        {
            Log.Warning(message);
        }

        public static void Warning(string format)
        {
            Log.Warning(format);
        }

        [StringFormatMethod("format")]
        public static void Warning(string format, params object[] args)
        {
            Log.WarningFormat(format, args);
        }
        
        public static bool IsErrorAllowed()
        {
            return Log.IsLogTypeAllowed(LogType.Error);
        }

        public static void Error(object message)
        {
            Log.Error(message);
        }

        public static void Error(string format)
        {
            Log.Error(format);
        }

        [StringFormatMethod("format")]
        public static void Error(string format, params object[] args)
        {
            Log.ErrorFormat(format, args);
        }

        public static void Exception(Exception message)
        {
            Log.Exception(message);
        }
    }
}