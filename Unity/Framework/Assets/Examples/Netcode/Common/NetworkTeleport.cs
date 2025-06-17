using Framework.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Examples.Netcode
{
    [RequireComponent(typeof(Collider))]
    public class NetworkTeleport : NetworkBehaviour
    {
        [Server(propertyName = nameof(networkManager))]
        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out NetworkPlayerControllerPhysics playerController))
            {
                var x = Random.Range(-10, 10);
                var z = Random.Range(-10, 10);
                playerController.Teleport(new Vector3(x, playerController.transform.position.y, z));
            }
        }
    }
}