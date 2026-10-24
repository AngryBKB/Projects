using System;
using Framework.Serialization;
using UnityEngine;
using Framework.Logger;

namespace Framework.Netcode
{
    [Serializable]
    public class NetworkVariable<T> : NetworkVariableBase
    {
        [SerializeField]
        private T currentValue;
        private T previousValue;

        public delegate void OnValueChangeDelegate(in T newValue, in T oldValue);

        public event OnValueChangeDelegate onValueChanged;
        private bool isOnValueChanging;
        
        public T value
        {
            get
            {
                return currentValue;
            }
            set
            {
                if (!CheckCanWrite())
                {
                    throw new InvalidOperationException("Client is not allowed to write to this NetworkVariable");
                }
                
                if (isOnValueChanging)
                {
                    throw new Exception("can't set value on onValueChanged callback.");
                }
                
                if (NetworkVariableSerialization<T>.IsEquals(ref currentValue, ref value))
                {
                    return;
                }
                
                previousValue = currentValue;
                currentValue = value;
                MarkDirty();
                InvokeOnValueChanged();
            }
        }

        public NetworkVariable(in T value, NetworkVariableReadPermission readPermission = NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission writePermission = NetworkVariableWritePermission.Server) : base(readPermission, writePermission)
        {
            currentValue = value;
            previousValue = default;
        }

        public override void Initialize(NetworkBehaviour networkBehaviour)
        {
            base.Initialize(networkBehaviour);
            previousValue = currentValue;
        }

        private void InvokeOnValueChanged()
        {
            if (onValueChanged != null)
            {
                try
                {
                    isOnValueChanging = true;
                    onValueChanged.Invoke(in currentValue, in previousValue);
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
                finally
                {
                    isOnValueChanging = false;
                }
            }
        }
        
        internal override void Write(BufferWriter writer)
        {
            NetworkVariableSerialization<T>.Write(writer, ref currentValue);
        }

        internal override void WriteDelta(BufferWriter writer)
        {
            NetworkVariableSerialization<T>.WriteDelta(writer, ref currentValue, ref previousValue);
        }

        internal override void Read(BufferReader reader)
        {
            var oldValue = currentValue;

            NetworkVariableSerialization<T>.Read(reader, ref currentValue);
            if (!NetworkVariableSerialization<T>.IsEquals(ref oldValue, ref currentValue))
            {
                previousValue = oldValue;
                InvokeOnValueChanged();
            }
        }

        internal override void ReadDelta(BufferReader reader)
        {
            var oldValue = currentValue;

            NetworkVariableSerialization<T>.ReadDelta(reader, ref currentValue);
            if (!NetworkVariableSerialization<T>.IsEquals(ref oldValue, ref currentValue))
            {
                previousValue = oldValue;
                InvokeOnValueChanged();
            }
        }
    }
}