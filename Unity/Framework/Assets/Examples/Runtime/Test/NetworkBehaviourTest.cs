using System;
using Framework.Logger;
using Framework.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Examples.Runtime
{
    public class NetworkBehaviourTest : NetworkBehaviour
    {
        [SerializeField]
        private NetworkVariable<int> num = new NetworkVariable<int>(10, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        
        [SerializeField]
        private NetworkVariable<int> num2 = new NetworkVariable<int>(20, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        
        [SerializeField]
        private NetworkVariable<MyStruct> data = new NetworkVariable<MyStruct>(new MyStruct(), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
        
        [Serializable]
        private struct MyStruct
        {
            [SerializeField]
            public int a;
            
            [SerializeField]
            private int b;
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
        }

        // protected override void InitializeVariables()
        // {
        //     base.InitializeVariables();
        //     
        //     num.Initialize(this);
        //     networkVariables.Add(num);
        //     
        //     num2.Initialize(this);
        //     networkVariables.Add(num2);
        // }
        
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