using System;

namespace Framework.ActionLists
{
    public class ActionList : TombstoneList<Action>
    {
        private static readonly Action<Action> invokeHandler = InvokeInternal;
        
        public void Invoke()
        {
            Foreach(invokeHandler);
        }

        private static void InvokeInternal(Action action)
        {
            action.Invoke();
        }
    }
}