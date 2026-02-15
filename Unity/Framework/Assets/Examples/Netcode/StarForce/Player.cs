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

            SetControlledAircraft(obj);
        }
        
        private void SetControlledAircraft(Aircraft inAircraft)
        {
            if (inAircraft != null)
            {
                OnAlive(inAircraft);
                SetControlledAircraftRpc(inAircraft);
            }
            else
            {
                OnDead();
                OnDeadRpc();
                Invoke(nameof(SpawnAircraft), 3f);
            }
        }

        [TargetRpc(sendToLocal = false)]
        private void SetControlledAircraftRpc(NetworkBehaviour inAircraft)
        {
            OnAlive((Aircraft)inAircraft);
        }
        
        private void Update()
        {
            if (isLocalPlayer && isAlive)
            {
                var horizontal = Input.GetAxisRaw("Horizontal");
                var vertical = Input.GetAxisRaw("Vertical");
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

        [TargetRpc(sendToLocal = false)]
        private void OnDeadRpc()
        {
            OnDead();
        }

        private void OnAlive(Aircraft inAircraft)
        {
            isAlive = true;
            controlledAircraft = inAircraft;

            if (isServer)
            {
                inAircraft.onDestroyEvent += OnControlledAircraftDestroy;
            }
        }
        
        private void OnDead()
        {
            isAlive = false;
            controlledAircraft = null;
        }
    }
}