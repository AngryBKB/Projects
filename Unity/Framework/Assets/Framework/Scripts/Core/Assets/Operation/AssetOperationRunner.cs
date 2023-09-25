using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    public class AssetOperationRunner : MonoBehaviour
    {
        private readonly List<AssetLoader.AssetOperation> operations = new List<AssetLoader.AssetOperation>();

        public void Run(AssetLoader.AssetOperation operation)
        {
            operations.Add(operation);
            operation.OnComplete += OnOperationComplete;

            StartCoroutine(operation.Run());
        }

        private void OnOperationComplete(Operation operation)
        {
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