using System.Collections;

namespace Framework.Core
{
    public class ProcedureOperation : Operation
    {
        public Procedure current { get; private set; }
        public Procedure procedure { get; private set; }

        public ProcedureOperation(Procedure current, Procedure procedure)
        {
            this.current = current;
            this.procedure = procedure;
        }

        internal IEnumerator Change()
        {
            if (current != null)
            {
                yield return current.Leave();
            }

            yield return procedure.Enter();
            yield return GameEntry.assets.UnloadUnusedAssets();
            isDone = true;
            InvokeComplete();
        }
    }
}