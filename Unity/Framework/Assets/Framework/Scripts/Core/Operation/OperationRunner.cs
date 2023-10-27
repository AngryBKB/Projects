using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public class OperationRunner : MonoBehaviour
    {
        private readonly List<Operation> operations = new List<Operation>();

        public void Run(Operation operation)
        {
            operations.Add(operation);
            operation.OnComplete += OnOperationComplete;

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
            var count = operations.Count;
            if (count == 0)
            {
                return;
            }
            
            for(var i = 0; i < count; i++)
            {
                var operation = operations[i];
                operation.Dispose();
            }
            
            operations.Clear();
        }
    }
}