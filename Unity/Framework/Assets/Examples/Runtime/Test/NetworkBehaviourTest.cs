using System;
using Examples.Extension;
using Framework.Logger;
using Framework.Netcode;
using Framework.Serialization;
using UnityEngine;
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
            if (Input.GetKeyDown(KeyCode.Z))
            {
                RandomValue(num);
                RandomValue(num2);
            }
            else if (Input.GetKeyDown(KeyCode.X))
            {
                RandomValue(num);
            }
            else if (Input.GetKeyDown(KeyCode.V))
            {
                RandomValue(num2);
            }
            else if (Input.GetKeyDown(KeyCode.B))
            {
                Add(5, new ArraySegment<ushort>(), null);
            }
            else if (Input.GetKeyDown(KeyCode.N))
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

        private void InitializeRpcs1111()
        {
            base.InitializeRpcs();
            RpcMessageHelpers.RegisterRpcReceiveHandler(this, 1, __RpcHandler_Add1);
            RpcMessageHelpers.RegisterRpcReceiveHandler(this, 2, __RpcHandler_Remove2);
        }
        
        private void Add(int a, ArraySegment<ushort> arraySegment, NetworkObject no)
        {
            var nm = networkManager;
            if (nm == null || !nm.isListening)
            {
                return;
            }
            
            if (rpcStage == 0 && networkManager.isServer)
            {
                //send to client
                var writer = StartClientRpc();
                writer.Write(a);
                writer.Write(arraySegment);
                writer.Write(nm, no);
                EndClientRpc(ref writer, 1, true);
            }
            
            if (rpcStage == 1 && networkManager.isClient)
            {
                rpcStage = 0;
                Debug.LogError(111);
            }
        }

        [ClientRpc]
        private void Add1(int a, ArraySegment<ushort> arraySegment, NetworkObject no)
        {
            
            Debug.LogError(111);
        }
        
        private void Remove(int a)
        {
            var nm = networkManager;
            if (nm == null || !nm.isListening)
            {
                return;
            }

            if (rpcStage == 0 && networkManager.isClient)
            {
                var requireOwnership = true;
                if (!requireOwnership || networkObject.isOwned)
                {
                    // send to server
                    var writer = StartServerRpc();
                    EndServerRpc(ref writer, 2);
                }
            }

            if (rpcStage == 1 && networkManager.isServer)
            {
                rpcStage = 0;
                Debug.LogError(222);
            }
        }

        [ServerRpc(requireOwnership = true)]
        private void Remove2(int a)
        {
            Debug.LogError(222);
        }

        private static void __RpcHandler_Add1(NetworkBehaviour target, BufferReader reader, NetworkConnection connection)
        {
            var nm = target.networkManager;
            if (nm == null || !nm.isListening)
            {
                return;
            }
            
            target.rpcStage = 1;
            target.rpcContext.sendConnection = connection;
            reader.Read(out int a);
            reader.Read(out ArraySegment<ushort> arraySegment);
            reader.Read(nm, out NetworkObject networkObject);
            ((NetworkBehaviourTest)target).Add(a, arraySegment, networkObject);
            target.rpcContext.Clear();
            target.rpcStage = 0;
        }
        
        private static void __RpcHandler_Remove2(NetworkBehaviour target, BufferReader reader, NetworkConnection connection)
        {
            var nm = target.networkManager;
            if (nm == null || !nm.isListening)
            {
                return;
            }

            var b = true;
            if (b && target.networkObject.ownerConnection != connection)
            {
                Debug.LogError("Only the owner can invoke a ServerRpc that requires ownership!", target);
                return;
            }
            
            target.rpcStage = 1;
            reader.Read(out int a);
            ((NetworkBehaviourTest)target).Remove(a);
            target.rpcStage = 0;
        }
        
        public override void OnStartHost()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStartHost));
        }
        
        public override void OnStopHost()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStopHost));
        }
        
        public override void OnStartServer()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStartServer));
        }
        
        public override void OnStopServer()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStopServer));
        }
        
        public override void OnStartClient()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStartClient));
        }
        
        public override void OnStopClient()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStopClient));
        }
        
        public override void OnStartLocalPlayer()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStartLocalPlayer));
        }
        
        public override void OnStopLocalPlayer()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStopLocalPlayer));
        }

        public override void OnSpawn()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnSpawn));
        }
        
        public override void OnDespawn()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnDespawn));
        }

        public override void OnStartAuthority()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStartAuthority));
            RandomValue(num);
            RandomValue(num2);
        }

        public override void OnStopAuthority()
        {
            Log.DebugFormat("{0}:{1}", nameof(NetworkBehaviourTest), nameof(OnStopAuthority));
        }
    }
}