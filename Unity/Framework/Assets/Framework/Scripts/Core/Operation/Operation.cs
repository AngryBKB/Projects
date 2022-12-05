using System.Collections;

namespace Framework.Core
{
    public class Operation : IEnumerator
    {
        public virtual bool isDone { get; protected set; }
        public virtual bool isError { get; protected set; }

        private Callback<Operation> onComplete;

        public event Callback<Operation> OnComplete
        {
            add
            {
                if (isDone)
                {
                    value.TryInvoke(this);
                }
                else
                {
                    onComplete += value;
                }
            }
            remove { onComplete -= value; }
        }

        public object Current
        {
            get { return null; }
        }

        protected void InvokeComplete()
        {
            onComplete.TryInvoke(this);
        }

        public virtual bool MoveNext()
        {
            return !isDone;
        }

        public virtual void Reset()
        {
            
        }
    }
}