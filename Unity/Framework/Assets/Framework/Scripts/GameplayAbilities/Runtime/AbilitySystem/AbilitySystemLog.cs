using System;
using Framework.Logger;
using JetBrains.Annotations;

namespace Framework.GameplayAbilities
{
    public static class AbilitySystemLog
    {
        public static bool IsDebugAllowed()
        {
            return Log.IsLogTypeAllowed(LogType.Log);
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
            Log.Debug(format, args);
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
            Log.Warning(format, args);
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
            Log.Error(format, args);
        }

        public static void Exception(Exception message)
        {
            Log.Exception(message);
        }
    }
}