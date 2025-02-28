using System;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Netcode;
using Framework.Serialization;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Examples
{
    public class NetcodePlayer : NetworkBehaviour
    {
        private NetworkTransform networkTransform;
        private const string MessageName = "message_name";
        public float speed = 5;

        public NetworkObject prefab;

        private NetworkObject networkObject1;

        private void Awake()
        {
            networkTransform = GetComponent<NetworkTransform>();
        }

        private void Update()
        {
            if (isLocalPlayer)
            {
                Move();

                if (Input.GetKeyDown(KeyCode.Z))
                {
                    Add(null);
                    var writer = new BufferWriter(1024);
                    writer.Write(1);

                    if (isServer)
                    {
                        networkManager.customMessageManager.SendNamedMessageToAll(MessageName, writer, sendToLocal: true);
                    }
                    else
                    {
                        networkManager.customMessageManager.SendNamedMessageToServer(MessageName, writer);
                    }

                    writer.Dispose();
                }
                else if (Input.GetKeyDown(KeyCode.X))
                {
                    Add1(null);
                    Add2(0);
                }
                else if (Input.GetKeyDown(KeyCode.T))
                {
                    var x = Random.Range(-10, 10);
                    var z = Random.Range(-10, 10);
                    Teleport(new Vector3(x, transform.position.y, z));
                }
            }

            if (isServer)
            {
                if (Input.GetKeyDown(KeyCode.Space))
                {
                    networkObject1 = Instantiate(prefab);
                    networkManager.Spawn(networkObject1);
                }

                if (Input.GetKeyDown(KeyCode.P))
                {
                    networkManager.networkServer.ReplacePlayerForConnection(networkManager.networkServer.localConnection, networkObject1);
                }
            }
        }

        private void Move()
        {
            var input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
            input = Vector3.ClampMagnitude(input, 1);
            transform.position += input * (speed * Time.deltaTime);
        }

        protected override void OnStartLocalPlayer()
        {
            base.OnStartLocalPlayer();
            networkManager.customMessageManager.RegisterNamedMessageHandler(MessageName, MessageNameHandler);

            Log.Debug(nameof(OnStartLocalPlayer), this);
        }

        protected override void OnStopLocalPlayer()
        {
            base.OnStopLocalPlayer();
            networkManager.customMessageManager.UnregisterNamedMessageHandler(MessageName);

            Log.Debug(nameof(OnStopLocalPlayer), this);
        }

        private void MessageNameHandler(NetworkConnection connection, BufferReader reader)
        {
            reader.Read(out int a);
            Log.Warning(a, this);
        }

        public void Teleport(Vector3 position)
        {
            transform.position = position;
            networkTransform.Teleport();
        }

        [ClientRpc]
        private void Add(byte[] bytes)
        {
            Log.Debug(nameof(Add), this);
        }

        [ServerRpc]
        private void Add1(MyStruct4[] struct4s)
        {
            Log.Debug(nameof(Add1), this);
        }

        [TargetRpc]
        private void Add2(float b)
        {
            Log.Error(nameof(Add2), this);

            var ls = new List<int>();
            ls.Add(1);
            foreach (var l in ls)
            {
                if (l < 0)
                {
                    return;
                }
            }

            Log.Error(1);
        }

        [Server(log = true)]
        private string TestSer(out short r)
        {
            Log.Error(1);
            r = 1;
            return "11";
        }

        [Client]
        private short TestSer(out string r)
        {
            Debug.LogError(1);
            r = "11";
            return 11;
        }
        
        [Owned]
        private short TestSer1(out string r)
        {
            Debug.LogError(1);
            r = "11";
            return 11;
        }

        protected override void OnStartAuthority()
        {
            Log.Debug(nameof(OnStartAuthority), this);
        }

        protected override void OnStopAuthority()
        {
            Log.Debug(nameof(OnStopAuthority), this);
        }
    }
}
