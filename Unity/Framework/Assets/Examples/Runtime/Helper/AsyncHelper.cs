using System;
using Cysharp.Threading.Tasks;
using Framework.Logger;

namespace Examples
{
    public static class AsyncHelper
    {
        /// <summary>
        /// 统一的 fire-and-forget 入口：异步异常会带上下文写入日志，
        /// 不会变成未观察异常，也不需要每个调用点重复 try/catch。
        /// </summary>
        public static void ForgetWithLog(this UniTask task, string context)
        {
            ForgetCore(task, context).Forget();
        }

        private static async UniTaskVoid ForgetCore(UniTask task, string context)
        {
            try
            {
                await task;
            }
            catch (OperationCanceledException)
            {
                // 主动取消不算错误。
            }
            catch (Exception e)
            {
                Log.ErrorFormat("{0} failed: {1}", context, e);
            }
        }
    }
}
