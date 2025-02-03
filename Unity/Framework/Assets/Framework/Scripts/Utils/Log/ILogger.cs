namespace Framework.Logger
{
    public interface ILogger
    {
        /// <summary>
        ///   <para>To runtime toggle debug logging [ON/OFF].</para>
        /// </summary>
        bool logEnabled { get; set; }

        /// <summary>
        ///   <para>To selective enable debug log message.</para>
        /// </summary>
        LogType filterLogType { get; set; }

        /// <summary>
        ///   <para>Check logging is enabled based on the LogType.</para>
        /// </summary>
        /// <param name="logType"></param>
        /// <returns>
        ///   <para>Retrun true in case logs of LogType will be logged otherwise returns false.</para>
        /// </returns>
        bool IsLogTypeAllowed(LogType logType);

        /// <summary>
        ///   <para>Logs message to the Unity Console using default logger.</para>
        /// </summary>
        /// <param name="logType"></param>
        /// <param name="message"></param>
        /// <param name="context"></param>
        /// <param name="tag"></param>
        void Log(LogType logType, object message);
        
        #if UNITY_5_3_OR_NEWER
        /// <summary>
        ///   <para>Logs message to the Unity Console using default logger.</para>
        /// </summary>
        /// <param name="logType"></param>
        /// <param name="message"></param>
        /// <param name="context"></param>
        /// <param name="tag"></param>
        void Log(LogType logType, object message, UnityEngine.Object context);
        #endif

        /// <summary>
        ///   <para>Logs a formatted message.</para>
        /// </summary>
        /// <param name="logType"></param>
        /// <param name="format"></param>
        /// <param name="args"></param>
        void LogFormat(LogType logType, string format, params object[] args);
    }

    public enum LogType
    {
        /// <summary>
        ///   <para>LogType used for Errors.</para>
        /// </summary>
        Error = 0,
        
        /// <summary>
        ///   <para>LogType used for Asserts. (These could also indicate an error inside Unity itself.)</para>
        /// </summary>
        Assert = 1,

        /// <summary>
        ///   <para>LogType used for Warnings.</para>
        /// </summary>
        Warning = 2,

        /// <summary>
        ///   <para>LogType used for regular log messages.</para>
        /// </summary>
        Log = 3,

        /// <summary>
        ///   <para>LogType used for Exceptions.</para>
        /// </summary>
        Exception = 4,
    }
}
