using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public sealed class ProcedureManager : Manager
    {
        private readonly Dictionary<Type, ProcedureData> datas = new Dictionary<Type, ProcedureData>();
        public Procedure last { get; private set; }
        public Procedure current { get; private set; }
        private ProcedureOperation operation;
        private ProcedureOperation pendingOperation;
        private CoroutineRunner coroutineRunner;

        public bool isLoading
        {
            get
            {
                return operation != null;
            }
        }

        public override IEnumerator Init()
        {
            var go = new GameObject(nameof(CoroutineRunner));
            go.transform.SetParent(transform);
            coroutineRunner = go.AddComponent<CoroutineRunner>();
            
            yield break;
        }

        public ProcedureOperation Change<T>() where T : Procedure, new()
        {
            var procedure = new T();
            return Change(procedure);
        }

        public ProcedureOperation Change(Type type)
        {
            if (Activator.CreateInstance(type) is Procedure procedure)
            {
                return Change(procedure);
            }
            
            return null;
        }

        public ProcedureOperation Change(Procedure target)
        {
            if (target == null || coroutineRunner == null)
            {
                Log.Error("procedure change rejected");
                return null;
            }
            
            if (operation != null)
            {
                if (!operation.isTargetEntering)
                {
                    operation.target.Dispose();
                    operation.Retarget(target);
                    return operation;
                }

                if (pendingOperation != null)
                {
                    pendingOperation.ClearForPending();
                }
                
                pendingOperation = new ProcedureOperation(null, target);
                return pendingOperation;
            }

            return ChangeInternal(new ProcedureOperation(current, target));
        }

        private ProcedureOperation ChangeInternal(ProcedureOperation op)
        {
            last = current;
            coroutineRunner.Run(RunChange(op));
            operation = op;
            return op;
        }

        private IEnumerator RunChange(ProcedureOperation op)
        {
            yield return RunRoutine(op.Change(), op);
        }

        private IEnumerator RunRoutine(IEnumerator routine, ProcedureOperation op)
        {
            while (true)
            {
                object step;
                try
                {
                    if (!routine.MoveNext())
                    {
                        yield break;
                    }

                    step = routine.Current;
                }
                catch (Exception e)
                {
                    Fail(e, op);
                    yield break;
                }

                if (step is IEnumerator nested)
                {
                    yield return RunRoutine(nested, op);
                    if (op.isError)
                    {
                        yield break;
                    }
                }
                else if (step != null)
                {
                    yield return step;
                }
            }
        }

        private void Fail(Exception exception, ProcedureOperation op)
        {
            Log.Exception(exception);
            op.ClearForPending();
            if (operation != op)
            {
                return;
            }

            operation = null;
            current = null;

            if (pendingOperation != null)
            {
                var next = pendingOperation;
                pendingOperation = null;
                next.Recurrent(null);
                ChangeInternal(next);
            }
        }

        public bool CurrentIs<T>() where T : Procedure
        {
            return current != null && current is T;
        }

        private void Update()
        {
            if (operation != null)
            {
                if (operation.isProcedureDone)
                {
                    current = operation.target;
                    var done = operation;
                    operation = null;
                    current.Start();
                    done.Complete();
                    
                    GameApplication.events.Dispatch(ProcedureEventType.ProcedureChange, last, current);
                    if (pendingOperation != null)
                    {
                        var next = pendingOperation;
                        pendingOperation = null;
                        next.Recurrent(current);
                        ChangeInternal(next);
                    }
                }
            }
            else if (current != null)
            {
                current.Update();
            }
        }

        public void SaveData(Procedure procedure, ProcedureData data)
        {
            if (procedure == null)
            {
                return;
            }

            SaveData(procedure.GetType(), data);
        }

        public void SaveData<T>(ProcedureData data) where T : Procedure
        {
            var type = typeof(T);
            SaveData(type, data);
        }

        public void SaveData(Type type, ProcedureData data)
        {
            if (type == null)
            {
                return;
            }
            
            if (data == null)
            {
                datas.Remove(type);
            }
            else
            {
                datas[type] = data;
            }
        }
        
        public ProcedureData GetData(Procedure procedure)
        {
            if (procedure == null)
            {
                return null;
            }
            
            datas.TryGetValue(procedure.GetType(), out var data);
            return data;
        }

        public void ClearDatas()
        {
            datas.Clear();
        }

        protected override void OnDispose()
        {
            if (coroutineRunner != null)
            {
                coroutineRunner.Stop();
            }

            if (pendingOperation != null)
            {
                pendingOperation.ClearForPending();
                pendingOperation = null;
            }
            
            if (operation != null)
            {
                operation.ClearForPending();
                operation = null;
            }
            else
            {
                if (current != null)
                {
                    current.Dispose();
                    current = null;
                }
            }
        }
        
#if UNITY_EDITOR
        public override void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendLine("Procedure Manager:");

            if (last != null)
            {
                builder.AppendFormat("Last: {0}\n", last);
            }
            
            if (current != null)
            {
                builder.AppendFormat("Current: {0}\n", current);
            }

            if (operation != null)
            {
                builder.AppendFormat("Next: {0}\n", operation.target);
            }
        }
#endif
        
    }
}