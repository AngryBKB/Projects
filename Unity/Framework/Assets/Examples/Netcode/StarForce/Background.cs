using Framework.Netcode;
using Framework.Serialization;
using UnityEngine;

namespace Examples.Netcode.StarForce
{
    public class Background : NetworkBehaviour
    {
        [SerializeField]
        private float scrollSpeed = -0.25f;
        
        [SerializeField]
        private float tileSize = 20;

        private float time;
        private Vector3 startPosition;

        private void Awake()
        {
            startPosition = transform.position;
        }

        private void Update()
        {
            time += Time.deltaTime;
            var newPosition = Mathf.Repeat(time * scrollSpeed, tileSize);
            transform.position = new Vector3(startPosition.x, startPosition.y + newPosition, startPosition.z);
        }

        protected override void OnSynchronizeNetworkBehaviour(BufferWriter writer, NetworkConnectionToClient targetConnection)
        {
            writer.Write(time);
        }

        protected override void OnSynchronizeNetworkBehaviour(BufferReader reader)
        {
            reader.Read(out time);
        }
    }
}