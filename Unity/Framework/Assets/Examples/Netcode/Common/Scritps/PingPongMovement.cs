using System;
using Framework.Netcode;
using UnityEngine;

namespace Examples.Netcode
{
    public class PingPongMovement : MonoBehaviour
    {
        public float speed = 1;
        public float scale = 2;
        public Vector3 direction = Vector3.forward;

        private Vector3 position;
        
        private void Awake()
        {
            position = transform.position;
        }

        [Server]
        private void Update()
        {
            var move = (float)Math.Sin(Time.time * speed) * scale;
            transform.position = position + direction * move;
        }
    }
}