using Framework.Pool;

namespace Framework.Core.Game
{
    internal static class TimerTaskPool
    {
        private static readonly ObjectPool<TimerTask> pool = new ObjectPool<TimerTask>(() => new TimerTask(), task => task.Clear());

        public static TimerTask Get()
        {
            return pool.Get();
        }
        
        public static void Release(TimerTask task)
        {
            pool.Release(task);
        }

        public static void Clear()
        {
            pool.Clear();
        }
    }
}