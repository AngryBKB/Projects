using System.Collections;

namespace Framework.Core.Game
{
    public abstract class Procedure
    {
        public virtual IEnumerator Enter()
        {
            yield break;
        }

        public virtual void Start()
        {
            
        }

        public virtual void Update()
        {
        }

        public virtual IEnumerator Leave()
        {
            yield break;
        }

        public virtual void Dispose()
        {
        }
    }
}