using Framework.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Examples.Netcode.Test
{
    public class NetcodeTeleport : NetworkBehaviour
    {
        [Server(propertyName = nameof(networkManager))]
        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out NetcodePlayer netcodePlayer))
            {
                var x = Random.Range(-10, 10);
                var z = Random.Range(-10, 10);
                netcodePlayer.Teleport(new Vector3(x, netcodePlayer.transform.position.y, z));
            }
        }
    }
}