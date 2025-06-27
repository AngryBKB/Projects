using System;
using Framework.Netcode;
using Framework.Serialization;
using UnityEngine;
using Examples.Extension;

namespace Examples.Netcode.StarForce
{
    public class Player : NetworkBehaviour
    {
        [SerializeField]
        private float moveSpeed = 1.5f;
        
        [SerializeField]
        public Aircraft aircraft;

        private bool isAlive;
        private Aircraft controlledAircraft;

        private void Link()
        {
            var writer = new BufferWriter(1024);
            writer.Write(networkManager, this);
        }

        public void SpawnAircraft()
        {
            var obj = Instantiate(aircraft);
            obj.transform.position = new Vector3(0, 1, 0);
            networkManager.Spawn(obj, networkObject.ownerConnection);

            SetControlledAircraft(aircraft);
        }
        
        private void SetControlledAircraft(NetworkBehaviour inAircraft)
        {
            controlledAircraft = inAircraft as Aircraft;
            if (controlledAircraft != null)
            {
                isAlive = true;
                controlledAircraft.onDestoryEvent += OnControlledAircraftDestroy;
                SetControlledAircraftRpc(inAircraft);
            }
            else
            {
                OnDeadRpc();
                Invoke(nameof(SpawnAircraft), 3f);
            }
        }

        [TargetRpc]
        private void SetControlledAircraftRpc(NetworkBehaviour inAircraft)
        {
            isAlive = true;
            controlledAircraft = inAircraft as Aircraft;
        }
        
        private void Update()
        {
            if (isLocalPlayer && isAlive)
            {
                var horizontal = Input.GetAxis("Horizontal");
                var vertical = Input.GetAxis("Vertical");
                if (horizontal != 0 || vertical != 0)
                {
                    var input = new Vector2(horizontal, vertical);
                    input.Normalize();
                    controlledAircraft.transform.position += (Vector3)(input * (moveSpeed * Time.deltaTime));
                }
            }
        }

        [Server(propertyName = nameof(networkManager), log = true)]
        private void OnControlledAircraftDestroy()
        {
            SetControlledAircraft(null);
        }

        [TargetRpc]
        private void OnDeadRpc()
        {
            isAlive = false;
            controlledAircraft = null;
        }
    }
}