using System.Collections.Generic;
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

            var temps = ListPool<Operation>.Get();
            temps.AddRange(operations);
            operations.Clear();

            for(var i = 0; i < count; i++)
            {
                var operation = temps[i];
                operation.isError = true;
                operation.Complete();
                operation.Dispose();
            }
            
            ListPool<Operation>.Release(temps);
        }

        public void Dispose()
        {
            ClearOperations();
        }
    }
}