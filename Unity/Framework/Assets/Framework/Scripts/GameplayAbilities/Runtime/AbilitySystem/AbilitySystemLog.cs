using System;
using Framework.Gameplay;
using JetBrains.Annotations;

namespace Framework.GameplayAbilities
{
    public static class AbilitySystemLog
    {
        public static bool IsDebugAllowed()
        {
            return GameplayLog.IsDebugAllowed();
        }
        
        public static void Debug(object message)
        {
            GameplayLog.Debug(message);
        }
        
        [StringFormatMethod("format")]
        public static void Debug(string format)
        {
            GameplayLog.Debug(format);
        }
 
        [StringFormatMethod("format")]
        public static void Debug(string format, params object[] args)
        {
            GameplayLog.Debug(format, args);
        }
        
        public static bool IsWarningAllowed()
        {
            return GameplayLog.IsWarningAllowed();
        }

        public static void Warning(object message)
        {
            GameplayLog.Warning(message);
        }

        public static void Warning(string format)
        {
            GameplayLog.Warning(format);
        }

        [StringFormatMethod("format")]
        public static void Warning(string format, params object[] args)
        {
            GameplayLog.Warning(format, args);
        }
        
        public static bool IsErrorAllowed()
        {
            return GameplayLog.IsErrorAllowed();
        }

        public static void Error(object message)
        {
            GameplayLog.Error(message);
        }

        public static void Error(string format)
        {
            GameplayLog.Error(format);
        }

        [StringFormatMethod("format")]
        public static void Error(string format, params object[] args)
        {
            GameplayLog.Error(format, args);
        }

        public static void Exception(Exception message)
        {
            GameplayLog.Exception(message);
        }
    }
}