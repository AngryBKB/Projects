using System;

namespace Framework.ActionLists
{
    public class ActionTList<T> : TombstoneList<Action<T>>
    {
        private static readonly Action<Action<T>, T> invokeHandler = InvokeInternal;

        public void Invoke(T t)
        {
            Foreach(invokeHandler, t);
        }
        
        private static void InvokeInternal(Action<T> action, T t)
        {
            action.Invoke(t);
        }
    }
}
