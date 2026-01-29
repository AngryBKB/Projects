using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core.Game
{
    public sealed class ProcedureManager : Manager
    {
        private readonly Dictionary<Type, ProcedureData> datas = new Dictionary<Type, ProcedureData>();
        public Procedure last { get; private set; }
        public Procedure current { get; private set; }
        private ProcedureOperation operation;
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
            if (isLoading)
            {
                coroutineRunner.Stop();
            }

            last = current;
            operation = new ProcedureOperation(current, target);
            coroutineRunner.Run(operation.Change());
            return operation;
        }

        public bool CurrentIs<T>() where T : Procedure
        {
            return current != null && current is T;
        }

        private void Update()
        {
            if (isLoading)
            {
                if (operation.isProcedureDone)
                {
                    current = operation.target;
                    operation.Complete();
                    operation = null;
                    current.Start();
                    
                    GameApplication.events.Dispatch(ProcedureEventType.ProcedureChange, last, current);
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