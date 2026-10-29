using System;
using System.Collections.Concurrent;
using Framework.Logger;

namespace Examples
{
    public static class GameThread
    {
        private static readonly ConcurrentQueue<Action> actions = new ConcurrentQueue<Action>();

        public static void Post(Action action)
        {
            actions.Enqueue(action);
        }

        public static void Run()
        {
            while (actions.TryDequeue(out var action))
            {
                try
                {
                    action();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
        }
    }
}
