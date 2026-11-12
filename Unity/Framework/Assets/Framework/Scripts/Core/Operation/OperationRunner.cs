using System;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Pool;
using UnityEngine;

namespace Framework.Core
{
    public class OperationRunner : MonoBehaviour
    {
        private readonly List<Operation> operations = new List<Operation>();

        public void Run(Operation operation)
        {
            operations.Add(operation);
            operation.onComplete += OnOperationComplete;

            StartCoroutine(operation.Run());
        }

        private void OnOperationComplete(Operation operation)
        {
            operation.Dispose();
            var count = operations.Count;
            for (var i = 0; i < count; i++)
            {
                var o = operations[i];
                if (o == operation)
                {
                    operations.RemoveAt(i);
                    break;
                }
            }
        }

        private void OnDisable()
        {
            ClearOperations();
        }

        private void ClearOperations()
        {
            var count = operations.Count;
            if (count == 0)
            {
                return;
            }

            var temps = ListPool.Get<Operation>();
            temps.AddRange(operations);
            operations.Clear();

            for(var i = 0; i < count; i++)
            {
                var operation = temps[i];
                try
                {
                    operation.isError = true;
                    operation.Complete();
                    operation.Dispose();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
            
            ListPool.Release(temps);
        }

        public void Dispose()
        {
            ClearOperations();
        }
    }
}