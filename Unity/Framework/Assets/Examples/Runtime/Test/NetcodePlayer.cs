using System.Collections.Generic;
using Examples;
using Framework.Logger;
using Framework.Netcode;
using Framework.Serialization;
using UnityEngine;

public class NetcodePlayer : NetworkBehaviour
{
    private const string MessageName = "message_name";
    public float speed = 5;

    public NetworkObject prefab;

    private NetworkObject networkObject1;
    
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
                    networkManager.customMessageManager.SendNamedMessageToAll(MessageName, writer, sendToLocal:true);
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

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();
        networkManager.customMessageManager.RegisterNamedMessageHandler(MessageName, MessageNameHandler);

        Log.Error(nameof(OnStartLocalPlayer), this);
    }

    public override void OnStopLocalPlayer()
    {
        base.OnStopLocalPlayer();
        networkManager.customMessageManager.UnregisterNamedMessageHandler(MessageName);

        Log.Error(nameof(OnStopLocalPlayer), this);
    }

    private void MessageNameHandler(NetworkConnection connection, BufferReader reader)
    {
        reader.Read(out int a);
        Log.Warning(a, this);
    }

    [ClientRpc]
    private void Add(byte[] bytes)
    {
        Debug.LogError(nameof(Add), this);
    }

    [ServerRpc]
    private void Add1(MyStruct4[] struct4s)
    {
        Debug.LogError(nameof(Add1), this);
    }

    [TargetRpc]
    private void Add2(float b)
    {
        Debug.LogError(nameof(Add2), this);

        var ls = new List<int>();
        ls.Add(1);
        foreach (var l in ls)
        {
            if (l < 0)
            {
                return;
            }
        }

        Debug.LogError(1);
    }

    [Server(log = true)]
    private string TestSer(out short r)
    {
        Debug.LogError(1);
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

    public override void OnStartAuthority()
    {
        Log.Error(nameof(OnStartAuthority), this);
    }

    public override void OnStopAuthority()
    {
        Log.Error(nameof(OnStopAuthority), this);
    }
}
