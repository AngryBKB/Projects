namespace Framework.Logger
{
    public interface ILogger
    {
        void Log(in LogEntry logEntry);

        void Dispose();
    }
}
