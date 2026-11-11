namespace Framework.Logger
{
    public enum LogType
    {
        /// <summary>调试信息，开发期常用，发布版本默认关闭。</summary>
        Debug = 1,

        /// <summary>警告，表明出现了非预期但可恢复的情况，需关注但不致命。</summary>
        Warning = 3,

        /// <summary>错误，表明功能未能正常完成，需要排查。</summary>
        Error = 4,

        /// <summary>异常，通常伴随抛出的异常对象，是最严重的级别。</summary>
        Exception = 5,
    }
}