using System;
using Framework.Logger;
using Framework.Netcode;
using UnityEngine;
using Examples.Extension;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace Examples
{
    public class NetworkBehaviourTest : NetworkBehaviour
    {
        [SerializeField]
        private NetworkVariable<int> num = new NetworkVariable<int>(10, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        
        [SerializeField]
        private NetworkVariable<int> num2 = new NetworkVariable<int>(20, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        
        [SerializeField]
        private NetworkVariable<MyStruct> data = new NetworkVariable<MyStruct>(new MyStruct(), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        
        [SerializeField]
        private NetworkVariable<MyStruct1> data1 = new NetworkVariable<MyStruct1>(new MyStruct1(), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

        [Serializable]
        public struct MyStruct
        {
            [SerializeField]
            public int a;
            
            [SerializeField]
            private int b;
        }
        
        [Serializable]
        public struct MyStruct1
        {
            [SerializeField]
            public int a1;
            
            [SerializeField]
            private int b1;
        }
        
        private void Awake()
        {
            num.onValueChanged += (in int cur, in int old) =>
            {
                Log.ErrorFormat("num.OnValueChange:new:{0}, old:{1}", cur, old);
            };
            
            num2.onValueChanged += (in int cur, in int old) =>
            {
                Log.ErrorFormat("num2.OnValueChange:new:{0}, old:{1}", cur, old);
            };

            // int a = 0;
            // a.Add1(1);
        }

        private void Test()
        {
            Extensions.Write(default, default, (NetworkObject)null);
        }

        private void Start()
        {
            var b = NetworkVariableSerialization<MyStruct1>.serializer;
            var a = NetworkVariableSerialization<MyStruct>.serializer;
            var a1 = NetworkVariableSerialization<byte>.serializer;
            var a2 = NetworkVariableSerialization<sbyte>.serializer;
            var a3 = NetworkVariableSerialization<short>.serializer;
            var a4 = NetworkVariableSerialization<ushort>.serializer;
            var a5 = NetworkVariableSerialization<int>.serializer;
            var a6 = NetworkVariableSerialization<uint>.serializer;
            var a7 = NetworkVariableSerialization<long>.serializer;
            var a8 = NetworkVariableSerialization<ulong>.serializer;
            var a85 = NetworkVariableSerialization<float>.serializer;
            var a33 = NetworkVariableSerialization<double>.serializer;
            
            var a9 = NetworkVariableSerialization<decimal>.serializer;
            var a10 = NetworkVariableSerialization<char>.serializer;
            var a11 = NetworkVariableSerialization<bool>.serializer;
            var a12 = NetworkVariableSerialization<string>.serializer;
        }

        private void Update()
        {
            if (ExampleInput.KeyPressed(Key.Z))
            {
                RandomValue(num);
                RandomValue(num2);
            }
            else if (ExampleInput.KeyPressed(Key.X))
            {
                RandomValue(num);
            }
            else if (ExampleInput.KeyPressed(Key.V))
            {
                RandomValue(num2);
            }
            else if (ExampleInput.KeyPressed(Key.B))
            {
                Add(5, new ArraySegment<ushort>(), null);
            }
            else if (ExampleInput.KeyPressed(Key.N))
            {
                Remove(5);
            }
        }

        private void RandomValue(NetworkVariable<int> value)
        {
            try
            {
                value.value = Random.Range(0, 1000);

            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }

        [ClientRpc]
        private void Add(int a, ArraySegment<ushort> arraySegment, NetworkObject no)
        {
            Debug.LogError(111);
        }

        [ServerRpc(requireOwnership = true)]
        private void Remove(int a)
        {
            Debug.LogError(222);
        }
        
        protected override void OnStartHost()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStartHost));
        }
        
        protected override void OnStopHost()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStopHost));
        }
        
        protected override void OnStartServer()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStartServer));
        }
        
        protected override void OnStopServer()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStopServer));
        }
        
        protected override void OnStartClient()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStartClient));
        }
        
        protected override void OnStopClient()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStopClient));
        }
        
        protected override void OnStartLocalPlayer()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStartLocalPlayer));
        }
        
        protected override void OnStopLocalPlayer()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStopLocalPlayer));
        }

        protected override void OnSpawn()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnSpawn));
        }
        
        protected override void OnDespawn()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnDespawn));
        }

        protected override void OnStartAuthority()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStartAuthority));
            RandomValue(num);
            RandomValue(num2);
        }

        protected override void OnStopAuthority()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStopAuthority));
        }
    }
}