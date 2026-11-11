using System;
using System.Text;

namespace Framework.Logger
{
    public readonly struct LogEntry
    {
        public readonly LogType logType;
        public readonly object message;
        public readonly string tag;
        public readonly object context;
        public readonly DateTime timestamp;

        public LogEntry(LogType logType, object message, string tag, object context, DateTime timestamp)
        {
            this.logType = logType;
            this.message = message;
            this.tag = tag;
            this.context = context;
            this.timestamp = timestamp;
        }
        
        public string Format()
        {
            var stringBuilder = new StringBuilder();
            Format(stringBuilder);
            return stringBuilder.ToString();
        }

        public void Format(StringBuilder stringBuilder)
        {
            stringBuilder.AppendFormat("{0:HH:mm:ss.fff} [{1}] [{2}]: {3}", timestamp, logType, string.IsNullOrEmpty(tag) ? "default" : tag, message);
        }
    }
}