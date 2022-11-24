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
            var scene = new T();
            return Change(scene);
        }

        public ProcedureOperation Change(Procedure scene)
        {
            if (isLoading)
            {
                Log.Error("cannot change procedure while loading another procedure");
                return null;
            }

            operation = new ProcedureOperation(current, scene);
            StartCoroutine(operation.Change());
            return operation;
        }

        public bool CurrentIs<T>() where T : Procedure
        {
            return current != null && current is T;
        }

        public override void Update()
        {
            if (isLoading)
            {
                if (operation.isDone)
                {
                    last = current;
                    current = operation.target;
                    operation = null;
                }
            }
            else
            {
                current?.Update();
            }
        }

        public void SaveData(Procedure scene, ProcedureData sceneData)
        {
            if (scene == null)
            {
                return;
            }

            if (sceneData == null)
            {
                datas.Remove(scene.GetType());
            }
            else
            {
                datas[scene.GetType()] = sceneData;
            }
        }

        public ProcedureData GetData(Procedure scene)
        {
            if (scene == null)
            {
                return null;
            }
            
            datas.TryGetValue(scene.GetType(), out var data);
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
    }
}