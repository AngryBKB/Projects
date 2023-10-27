using System.Collections;

namespace Framework.Core
{
    public class ProcedureOperation : Operation
    {
        public Procedure current { get; private set; }
        public Procedure target { get; private set; }

        public ProcedureOperation(Procedure current, Procedure target)
        {
            this.current = current;
            this.target = target;
        }

        internal IEnumerator Change()
        {
            if (current != null)
            {
                yield return current.Leave();
                current.Dispose();
            }

            yield return target.Enter();
            yield return GameEntry.assets.UnloadUnusedAssets();
            isDone = true;
            InvokeComplete();
        }
    }
}