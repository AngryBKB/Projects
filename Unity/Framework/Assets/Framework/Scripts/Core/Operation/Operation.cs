using System.Collections;

namespace Framework.Core
{
    public class Operation : IEnumerator
    {
        public bool isDone { get; protected set; }
        public bool isError { get; protected set; }
        
        public virtual bool MoveNext()
        {
            if (isError)
            {
                return false;
            }
            
            return isDone == false;
        }

        public virtual void Reset()
        {
            
        }

        public object Current
        {
            get
            {
                return null;
            }
        }
    }
}