using System;
using System.IO;
using System.Text;

namespace Framework.Logger
{
    public class FileLogger : ILogger
    {
        private readonly int bufferThreshold;
        private readonly string filePath;
        
        private readonly object syncRoot = new object();
        private readonly StringBuilder logBuffer = new StringBuilder(4096);
        private readonly StringBuilder lineBuilder = new StringBuilder(1024);
        private int bufferCount;

        public FileLogger(string directory, string fileName, int bufferThreshold)
        {
            if (string.IsNullOrEmpty(directory))
            {
                throw new ArgumentNullException(nameof(directory));
            }
            
            if (string.IsNullOrEmpty(fileName))
            {
                throw new ArgumentNullException(nameof(fileName));
            }
            
            this.bufferThreshold = bufferThreshold;
            filePath = Path.Combine(directory, fileName);
        }
        
        public void Log(in LogEntry logEntry)
        {
            string pending = null;
            lock (syncRoot)
            {
                lineBuilder.Clear();
                logEntry.Format(lineBuilder);
                logBuffer.AppendLine(lineBuilder.ToString());
                lineBuilder.Clear();
                bufferCount += 1;

                if (bufferCount >= bufferThreshold)
                {
                    pending = TakeLocked();
                }
            }

            Write(pending);
        }

        public void Flush()
        {
            string pending;
            lock (syncRoot)
            {
                pending = TakeLocked();
            }

            Write(pending);
        }
        
        private string TakeLocked()
        {
            if (bufferCount == 0)
            {
                return null;
            }

            var pending = logBuffer.ToString();
            logBuffer.Clear();
            bufferCount = 0;
            return pending;
        }

        private void Write(string pending)
        {
            if (string.IsNullOrEmpty(pending))
            {
                return;
            }

            File.AppendAllText(filePath, pending);
        }
        
        public void Dispose()
        {
            Flush();
        }
    }
}