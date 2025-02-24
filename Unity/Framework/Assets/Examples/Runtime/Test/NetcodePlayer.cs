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
            Add();
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            Add1();
        }
    }

    [ClientRpc]
    private void Add()
    {
        Debug.LogError(nameof(Add), this);
    }

    [ServerRpc]
    private void Add1()
    {
        Debug.LogError(nameof(Add1), this);
    }
}
