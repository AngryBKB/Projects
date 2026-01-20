using System.Collections.Generic;

namespace Framework.Core
{
    public class OperationContainer : Operation
    {
        private readonly List<Operation> operations = new List<Operation>();

        public override bool isDone
        {
            get
            {
                var count = operations.Count;
                if (count == 0)
                {
                    return true;
                }

                for (var i = 0; i < count; i++)
                {
                    var operation = operations[i];
                    if (!operation.isDone)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public void Add(Operation operation)
        {
            operations.Add(operation);
        }

        public override void Dispose()
        {
            operations.Clear();
            base.Dispose();
        }
    }
}