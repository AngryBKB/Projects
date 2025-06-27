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

        public Aircraft controlledAircraft;

        // protected override void OnStartServer()
        // {
        //     var obj = Instantiate(aircraft);
        //     obj.transform.position = new Vector3(0, 1, 0);
        //     networkManager.Spawn(obj, networkObject.ownerConnection);
        //     
        //     SetControlledAircraft(obj);
        // }

        private void Link()
        {
            var writer = new BufferWriter(1024);
            writer.Write(networkManager, this);
        }

        [TargetRpc]
        public void SetControlledAircraft(NetworkBehaviour inAircraft)
        {
            controlledAircraft = inAircraft as Aircraft;
        }

        private void Update()
        {
            if (isLocalPlayer)
            {
                var horizontal = Input.GetAxis("Horizontal");
                var vertical = Input.GetAxis("Vertical");
                if (horizontal != 0 || vertical != 0)
                {
                    var input = new Vector2(horizontal, vertical).normalized;
                    controlledAircraft.transform.position += (Vector3)(input * (moveSpeed * Time.deltaTime));
                }
            }
        }
    }
}