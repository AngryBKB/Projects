namespace Framework.CodeGen
{
    public static class Logger
    {
        public static ILogger Create()
        {
            return new ILPostProcessorLogger();
        }
    }
}