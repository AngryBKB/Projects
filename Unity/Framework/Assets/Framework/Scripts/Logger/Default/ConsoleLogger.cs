using System;
using System.Text;

namespace Framework.Logger
{
    public class ConsoleLogger : ILogger
    {
        private readonly StringBuilder buffer = new StringBuilder(4096);

        public void Log(in LogEntry logEntry)
        {
            buffer.Clear();
            logEntry.Format(buffer);
            Console.WriteLine(buffer.ToString());
        }

        public void Dispose()
        {
            // Do nothing
        }
    }
}