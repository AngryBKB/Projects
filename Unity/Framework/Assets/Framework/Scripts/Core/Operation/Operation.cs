using System.Collections;

namespace Framework.Core
{
    public class Operation : IEnumerator
    {
        public virtual bool isDone { get; protected set; }
        public virtual bool isError { get; protected internal set; }

        private Callback<Operation> onCompleteEvent;

        public event Callback<Operation> onComplete
        {
            add
            {
                if (isDone)
                {
                    value.TryInvoke(this);
                }
                else
                {
                    onCompleteEvent += value;
                }
            }
            remove { onCompleteEvent -= value; }
        }
        
        public virtual IEnumerator Run()
        {
            yield break;
        }

        public object Current
        {
            get { return null; }
        }

        public virtual void Complete()
        {
            if (isDone)
            {
                return;
            }

            isDone = true;
            OnComplete();
            InvokeComplete();
        }

        protected virtual void OnComplete()
        {
            
        }
        
        protected void InvokeComplete()
        {
            onCompleteEvent.TryInvoke(this);
        }

        public void MarkError()
        {
            isError = true;
        }
        
        public virtual bool MoveNext()
        {
            return !isDone;
        }

        public virtual void Reset()
        {
        }

        public virtual void Dispose()
        {
            onCompleteEvent = null;
        }
    }
}