using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode
{
    [RequireComponent(typeof(Collider2D))]
    public class NetworkTeleport2D : NetworkBehaviour
    {
        [Server(propertyName = nameof(networkManager))]
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out NetworkPlayerControllerPhysics2D playerController))
            {
                var x = Random.Range(-10, 10);
                var y = Random.Range(-10, 10);
                playerController.Teleport(new Vector3(x, y, playerController.transform.position.z));
            }
        }
    }
}