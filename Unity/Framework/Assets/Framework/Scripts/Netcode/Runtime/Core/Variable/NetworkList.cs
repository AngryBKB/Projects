using System.Collections.Generic;
using Framework.Serialization;

namespace Framework.Netcode
{
    public class NetworkList<T> : NetworkVariableBase where T : unmanaged
    {
        private readonly List<T> list = new List<T>();
        private readonly List<NetworkListEvent<T>> dirtyEvents = new List<NetworkListEvent<T>>();

        public override bool IsDirty()
        {
            return base.IsDirty() || dirtyEvents.Count > 0;
        }

        internal override void Write(BufferWriter writer)
        {
            var count = list.Count;
            writer.Write(count);

            for (var i = 0; i < count; i++)
            {
                writer.Write(list[i]);
            }
        }

        internal override void WriteDelta(BufferWriter writer)
        {
            throw new System.NotImplementedException();
        }

        internal override void Read(BufferReader reader)
        {
            list.Clear();
            
            reader.Read(out int count);
            for (var i = 0; i < count; i++)
            {
                reader.Read(out T value);
                list.Add(value);
            }
        }

        internal override void ReadDelta(BufferReader reader)
        {
            throw new System.NotImplementedException();
        }

        public void Add(in T value)
        {
            list.Add(value);
        }

        public void Remove(in T value)
        {
            list.Remove(value);
        }

        public override void Dispose()
        {
            list.Clear();
            dirtyEvents.Clear();
        }
    }
    
    public struct NetworkListEvent<T>
    {
        public T value;
    }
}