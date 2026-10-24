using System;
using System.Collections;

namespace Framework.Core.Game
{
    public class ProcedureOperation : Operation
    {
        public Procedure current { get; private set; }
        public Procedure target { get; private set; }
        internal bool isProcedureDone { get; private set; }
        internal bool isTargetEntering { get; private set; }

        public ProcedureOperation(Procedure current, Procedure target)
        {
            this.current = current;
            this.target = target;
        }

        public void Recurrent(Procedure newCurrent)
        {
            current = newCurrent;
        }
        
        public void Retarget(Procedure newTarget)
        {
            target = newTarget;
        }
        
        internal IEnumerator Change()
        {
            if (current != null)
            {
                yield return current.Leave();
                current.Dispose();
            }

            isTargetEntering = true;
            yield return target.Enter();
            
            yield return Assets.current.UnloadUnusedAssets();
            isProcedureDone = true;
        }

        internal void ClearForPending()
        {
            if (current != null && !isTargetEntering)
            {
                current.Dispose();
            }
            
            if (target != null)
            {
                target.Dispose();
            }

            isProcedureDone = true;
            isError = true;
            Complete();
        }
    }
}