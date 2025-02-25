using System.Collections.Generic;
using Examples;
using Framework.Netcode;
using UnityEngine;

public class NetcodePlayer : NetworkBehaviour
{
    private void Update()
    {
        if (!isLocalPlayer)
        {
            return;
        }
        
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Add(null);
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            Add1(null);
            Add2(0);
        }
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
}
