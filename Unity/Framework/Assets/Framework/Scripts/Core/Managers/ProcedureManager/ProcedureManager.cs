using System;
using System.Collections.Generic;

namespace Framework.Core
{
    public sealed class ProcedureManager : Manager
    {
        private readonly Dictionary<Type, ProcedureData> datas = new Dictionary<Type, ProcedureData>();
        public Procedure last { get; private set; }
        public Procedure current { get; private set; }
        private ProcedureOperation operation;

        public bool isLoading
        {
            get
            {
                return operation != null;
            }
        }

        public ProcedureOperation Change<T>() where T : Procedure, new()
        {
            var procedure = new T();
            return Change(procedure);
        }

        public ProcedureOperation Change(Procedure target)
        {
            if (isLoading)
            {
                Log.Error("cannot change procedure while loading");
                return null;
            }

            last = current;
            operation = new ProcedureOperation(current, target);
            StartCoroutine(operation.Change());
            return operation;
        }

        public bool CurrentIs<T>() where T : Procedure
        {
            return current != null && current is T;
        }

        protected override void Update()
        {
            if (isLoading)
            {
                if (operation.isDone)
                {
                    current = operation.target;
                    operation = null;
                }
            }
            else
            {
                current?.Update();
            }
        }

        public void SaveData(Procedure procedure, ProcedureData data)
        {
            if (procedure == null)
            {
                return;
            }

            if (data == null)
            {
                datas.Remove(procedure.GetType());
            }
            else
            {
                datas[procedure.GetType()] = data;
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

        public override void Dispose()
        {
            if (current != null)
            {
                current.Dispose();
                current = null;
            }

            operation = null;
            base.Dispose();
        }
        
#if UNITY_EDITOR
        public override string ToString()
        {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("Procedure Manager:");

            if (last != null)
            {
                builder.AppendLine($"Last: {last}");
            }
            
            if (current != null)
            {
                builder.AppendLine($"Current: {current}");
            }

            if (operation != null)
            {
                builder.AppendLine($"Next: {operation.target}");
            }
            
            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
        
    }
}