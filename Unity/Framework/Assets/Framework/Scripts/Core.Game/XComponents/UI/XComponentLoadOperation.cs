using UnityEngine;

namespace Framework.Core.Game
{
    public class XComponentLoadOperation : Operation
    {
        public Object target { get; private set; }
        public string path { get; private set; }
        public string name { get; private set; }
        public bool isWebAsset { get; internal set; }
        
        public State state { get; internal set; }
        
        public static readonly XComponentLoadOperation errorOperation = new XComponentLoadOperation()
        {
            isDone = true,
            isError = true,
            state = State.Loaded,
        };
        
        public enum State
        {
            Waiting,
            Loading,
            Loaded,
            Canceled,
        }

        public XComponentLoadOperation()
        {
            
        }
        
        public XComponentLoadOperation(Object target, string path, string name, bool isWebAsset = false)
        {
            this.target = target;
            this.path = path;
            this.name = name;
            this.isWebAsset = isWebAsset;
            state = State.Waiting;
        }
        
        public static void CheckLastOperation(ref XComponentLoadOperation operation)
        {
            var lastOperation = operation;
            operation = null;
            
            if (lastOperation != null)
            {
                if (lastOperation.state == State.Waiting ||
                    lastOperation.state == State.Loading)
                {
                    lastOperation.state = State.Canceled;
                    lastOperation.Complete();
                }
            }
        }
        
        public void SetState(State newState)
        {
            state = newState;
        }
    }
}